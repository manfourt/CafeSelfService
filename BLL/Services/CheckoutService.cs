using System;
using System.Collections.Generic;
using System.Linq;
using CafeSelfService.DomainModel;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Errors;
using CafeSelfService.Interfaces.Repository;
using CafeSelfService.Interfaces.Services;

namespace CafeSelfService.BLL.Services
{
    // Оформление и оплата заказа.
    public class CheckoutService : ICheckoutService
    {
        private readonly IDbRepos db;
        private readonly ICardPaymentGateway cardGateway;
        private readonly IReceiptPrinter receiptPrinter;
        private readonly ICouponService coupons;

        public CheckoutService(IDbRepos repos, ICardPaymentGateway cardGateway, IReceiptPrinter receiptPrinter, ICouponService coupons)
        {
            db = repos;
            this.cardGateway = cardGateway;
            this.receiptPrinter = receiptPrinter;
            this.coupons = coupons;
        }

        public CheckoutQuoteDto GetQuote(OrderDto order)
        {
            if ((order.Status != OrderStatusDto.Created && order.Status != OrderStatusDto.Unpaid) ||
                (order.Items.Count == 0 && order.Coupon == null))
            {
                throw new CheckoutException(CheckoutErrorCode.EmptyCart);
            }
            return CalculateQuote(order);
        }

        public IReadOnlyList<DishDiscountPreviewDto> GetActiveDiscounts(string customerLogin)
        {
            var result = new List<DishDiscountPreviewDto>();
            if (db.Accounts.GetRole(customerLogin) != 0)
            {
                return result;
            }

            DateTime now = db.Orders.GetDatabaseTime();
            List<DishPurchaseStatsDto> history = db.Orders.GetDishPurchaseStats(
                customerLogin,
                now.AddDays(-DiscountRules.HistoryDays),
                now);
            foreach (DishPurchaseStatsDto item in DiscountRules.SelectTopDishes(history))
            {
                decimal percent = DiscountRules.GetPercent(item.OrderCount, now);
                if (percent > 0m)
                {
                    result.Add(new DishDiscountPreviewDto
                    {
                        DishId = item.DishId,
                        DishName = item.DishName,
                        DiscountPercent = percent
                    });
                }
            }
            return result;
        }

        public PaymentResultDto Pay(OrderDto order, CheckoutQuoteDto quote, PaymentType type, bool useBonus, CardDetailsDto card, bool needReceipt)
        {
            if (order.Status != OrderStatusDto.Unpaid)
            {
                throw new CheckoutException(CheckoutErrorCode.OrderNotAwaitingPayment);
            }

            CheckoutQuoteDto current = CalculateQuote(order);
            if (current.Total != quote.Total || current.Discount != quote.Discount ||
                current.AvailableBonus != quote.AvailableBonus || current.CouponId != quote.CouponId ||
                current.CouponDiscount != quote.CouponDiscount || current.AutomaticDiscount != quote.AutomaticDiscount)
            {
                throw new CheckoutException(CheckoutErrorCode.QuoteChanged);
            }

            decimal bonus = type == PaymentType.Bonus ? quote.Total :
                useBonus ? Math.Min(quote.Total, quote.AvailableBonus) : 0m;
            if (bonus > quote.AvailableBonus)
            {
                throw new CheckoutException(CheckoutErrorCode.InsufficientBonuses);
            }

            decimal remainder = quote.Total - bonus;
            if (remainder > 0 && type == PaymentType.Card && !cardGateway.SendRequisites(remainder, card))
            {
                throw new CheckoutException(CheckoutErrorCode.PaymentDeclined);
            }

            decimal accruedBonus = 0m;
            decimal? bonusBalanceAfter = null;
            PaymentResultDto result;
            db.BeginTransaction();
            try
            {
                // Проверяем сумму и списываем бонусы в одной транзакции.
                CheckoutQuoteDto currentInTransaction = CalculateQuote(order);
                if (currentInTransaction.Total != quote.Total || currentInTransaction.Discount != quote.Discount ||
                    currentInTransaction.AvailableBonus < bonus || currentInTransaction.CouponId != quote.CouponId ||
                    currentInTransaction.CouponDiscount != quote.CouponDiscount ||
                    currentInTransaction.AutomaticDiscount != quote.AutomaticDiscount)
                {
                    throw new CheckoutException(CheckoutErrorCode.QuoteChanged);
                }
                CouponDto appliedCoupon = order.Coupon == null ? null : coupons.GetCouponForOrder(order.Coupon.Id);

                if (bonus > 0 && !db.Accounts.TryDebitBonus(order.CustomerLogin, bonus))
                {
                    throw new CheckoutException(CheckoutErrorCode.InsufficientBonuses);
                }

                short? role = db.Accounts.GetRole(order.CustomerLogin);
                if (!role.HasValue)
                {
                    throw new InvalidOperationException("Customer account was not found.");
                }

                DateTime paidAt = db.Orders.GetDatabaseTime();
                var orderEntity = new tableorder
                {
                    customer = order.CustomerLogin,
                    customer_type = role.Value,
                    datetime = paidAt,
                    status = (short)OrderStatusDto.Paid,
                    id_coupon = appliedCoupon == null ? (int?)null : appliedCoupon.Id,
                    totalamount = quote.Total,
                    discountamount = quote.Discount
                };
                db.Orders.Create(orderEntity);
                db.Save();

                List<OrderItemDto> orderLines = BuildOrderLines(order, appliedCoupon);
                var itemEntities = new List<tableorderitem>();
                foreach (OrderItemDto item in orderLines)
                {
                    var itemEntity = new tableorderitem
                    {
                        id_order = orderEntity.id,
                        id_dish = item.DishId,
                        quantity = item.Quantity,
                        price = item.Price
                    };
                    db.OrderItems.Create(itemEntity);
                    itemEntities.Add(itemEntity);
                }
                db.Save();

                if (bonus > 0)
                {
                    db.Payments.Create(new tablepayment
                    {
                        id_order = orderEntity.id,
                        amount = bonus,
                        datetime = paidAt,
                        type = (short)PaymentType.Bonus
                    });
                }
                if (remainder > 0)
                {
                    db.Payments.Create(new tablepayment
                    {
                        id_order = orderEntity.id,
                        amount = remainder,
                        datetime = paidAt,
                        type = (short)type
                    });
                }
                db.Save();

                for (int i = 0; i < orderLines.Count; i++)
                {
                    db.Orders.SaveOrderItemIngredients(itemEntities[i].id, orderLines[i].Ingredients);
                }

                // Бонусы получает только клиент. База начисления — сумма,
                // фактически внесённая картой или наличными, без списанных бонусов.
                if (role.Value == 0)
                {
                    accruedBonus = BonusRules.CalculateAccrual(quote.Total - bonus);
                    if (accruedBonus > 0m && !db.Accounts.TryCreditBonus(order.CustomerLogin, accruedBonus))
                    {
                        throw new InvalidOperationException("Customer account was not found.");
                    }

                    bonusBalanceAfter = db.Accounts.GetBonusBalance(order.CustomerLogin);
                    if (!bonusBalanceAfter.HasValue)
                    {
                        throw new InvalidOperationException("Customer account was not found.");
                    }
                }

                db.Commit();

                result = new PaymentResultDto
                {
                    OrderId = orderEntity.id,
                    BonusSpent = bonus,
                    AccruedBonus = accruedBonus,
                    BonusBalanceAfter = bonusBalanceAfter
                };
                if (needReceipt)
                {
                    ReceiptDto receipt = BuildReceipt(order, orderEntity.id, quote, type, bonus, paidAt, accruedBonus, bonusBalanceAfter);
                    try
                    {
                        result.Receipt = receiptPrinter.Save(receipt);
                    }
                    catch (Exception)
                    {
                        result.Receipt = new ReceiptPrintResultDto { Success = false };
                    }
                }
            }
            catch
            {
                db.Rollback();
                throw;
            }
            return result;
        }

        public IReadOnlyList<OrderSummaryDto> GetOrders(string administratorLogin)
        {
            EnsureManagementAccess(administratorLogin);
            return db.Orders.GetPaidOrdersForAdministrator(administratorLogin).Select(order =>
            {
                OrderStatusDto status = (OrderStatusDto)order.status;
                return new OrderSummaryDto
                {
                    Id = order.id,
                    Customer = order.customer,
                    DateTime = order.datetime,
                    Total = order.totalamount,
                    Status = status,
                    CanAdvance = OrderStatusRules.CanAdvance(status)
                };
            }).ToList();
        }

        public void AdvanceOrder(string administratorLogin, int id, OrderStatusDto expected)
        {
            EnsureManagementAccess(administratorLogin);
            OrderStatusDto next = OrderStatusRules.Next(expected);
            if (!db.Orders.TryChangeOrderStatus(administratorLogin, id, expected, next))
            {
                throw new CheckoutException(CheckoutErrorCode.OrderStatusChanged);
            }
        }

        private void EnsureManagementAccess(string login)
        {
            short? role = db.Accounts.GetRole(login);
            if (!AccessRules.CanManage(role, login))
            {
                throw new CheckoutException(CheckoutErrorCode.ManagementAccessDenied);
            }
        }

        private CheckoutQuoteDto CalculateQuote(OrderDto order)
        {
            CustomerBenefitsDto benefits = db.Orders.GetCustomerBenefits(order.CustomerLogin);
            decimal regularSubtotal = order.Items.Sum(item => item.Total);
            DateTime checkoutTime = db.Orders.GetDatabaseTime();
            var automaticLines = new List<AutomaticDiscountLineDto>();
            decimal automaticDiscount = 0m;
            short? role = db.Accounts.GetRole(order.CustomerLogin);

            if (role == 0 && order.Items.Count > 0)
            {
                List<DishPurchaseStatsDto> history = db.Orders.GetDishPurchaseStats(
                    order.CustomerLogin,
                    checkoutTime.AddDays(-DiscountRules.HistoryDays),
                    checkoutTime);
                Dictionary<int, decimal> favouritePercents = DiscountRules.GetFavouriteDiscounts(history, checkoutTime);

                foreach (OrderItemDto item in order.Items)
                {
                    decimal percent;
                    if (!favouritePercents.TryGetValue(item.DishId, out percent))
                    {
                        continue;
                    }

                    decimal originalTotal = item.Price * item.Quantity;
                    decimal lineDiscount = DiscountRules.CalculateLineDiscount(item.Price, item.Quantity, percent);
                    if (lineDiscount <= 0m)
                    {
                        continue;
                    }

                    automaticLines.Add(new AutomaticDiscountLineDto
                    {
                        DishId = item.DishId,
                        DishName = item.Name,
                        Price = item.Price,
                        Quantity = item.Quantity,
                        DiscountPercent = percent,
                        OriginalTotal = originalTotal,
                        DiscountAmount = lineDiscount,
                        PayableTotal = originalTotal - lineDiscount
                    });
                    automaticDiscount += lineDiscount;
                }
            }

            decimal couponPrice = 0m;
            decimal couponDiscount = 0m;
            int? couponId = null;

            if (order.Coupon != null)
            {
                CouponDto actualCoupon = coupons.GetCouponForOrder(order.Coupon.Id);
                decimal regularCouponTotal = actualCoupon.Dishes.Sum(dish => dish.Price);
                couponId = actualCoupon.Id;
                couponPrice = actualCoupon.FixedPrice;
                couponDiscount = regularCouponTotal - couponPrice;
            }

            return new CheckoutQuoteDto
            {
                Discount = automaticDiscount + couponDiscount,
                AutomaticDiscount = automaticDiscount,
                AutomaticDiscountLines = automaticLines,
                Total = regularSubtotal - automaticDiscount + couponPrice,
                AvailableBonus = benefits.BonusBalance,
                CouponId = couponId,
                CouponDiscount = couponDiscount
            };
        }

        private static List<OrderItemDto> BuildOrderLines(OrderDto order, CouponDto coupon)
        {
            var lines = new List<OrderItemDto>(order.Items);
            if (coupon == null)
            {
                return lines;
            }

            foreach (DishDto dish in coupon.Dishes)
            {
                var item = new OrderItemDto
                {
                    DishId = dish.Id,
                    Name = dish.Name,
                    Price = dish.Price,
                    Quantity = 1,
                    Total = dish.Price
                };
                if (dish.Ingredients != null)
                {
                    item.Ingredients = dish.Ingredients.Select(ingredient => new OrderIngredientDto
                    {
                        Name = ingredient.Name,
                        Quantity = ingredient.Quantity
                    }).ToList();
                }
                lines.Add(item);
            }
            return lines;
        }

        private static ReceiptDto BuildReceipt(OrderDto order, int orderId, CheckoutQuoteDto quote, PaymentType type, decimal bonus, DateTime paidAt,
            decimal accruedBonus, decimal? bonusBalanceAfter)
        {
            var receipt = new ReceiptDto
            {
                OrderId = orderId,
                DateTime = paidAt,
                CustomerLogin = order.CustomerLogin,
                Subtotal = quote.Total + quote.Discount,
                Discount = quote.Discount,
                AutomaticDiscount = quote.AutomaticDiscount,
                AutomaticDiscountLines = new List<AutomaticDiscountLineDto>(
                    quote.AutomaticDiscountLines ?? new List<AutomaticDiscountLineDto>()),
                Total = quote.Total,
                BonusSpent = bonus,
                AccruedBonus = accruedBonus,
                BonusBalanceAfter = bonusBalanceAfter
            };
            if (order.Coupon != null)
            {
                receipt.CouponId = order.Coupon.Id;
                receipt.CouponPrice = order.Coupon.FixedPrice;
                receipt.CouponItems = order.Coupon.Dishes.Select(dish => dish.Name).ToList();
            }

            foreach (OrderItemDto item in order.Items)
            {
                receipt.Items.Add(new ReceiptItemDto
                {
                    Name = item.Name,
                    Quantity = item.Quantity,
                    Price = item.Price,
                    Total = item.Total,
                    ExcludedIngredients = item.ExcludedIngredients == null
                        ? new List<string>()
                        : new List<string>(item.ExcludedIngredients)
                });
            }

            if (bonus > 0)
            {
                receipt.Payments.Add(new ReceiptPaymentDto { Type = PaymentType.Bonus, Amount = bonus });
            }
            decimal remainder = quote.Total - bonus;
            if (remainder > 0)
            {
                receipt.Payments.Add(new ReceiptPaymentDto { Type = type, Amount = remainder });
            }
            return receipt;
        }
    }
}
