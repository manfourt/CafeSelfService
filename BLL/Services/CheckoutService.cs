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

        public CheckoutService(IDbRepos repos, ICardPaymentGateway cardGateway, IReceiptPrinter receiptPrinter)
        {
            db = repos;
            this.cardGateway = cardGateway;
            this.receiptPrinter = receiptPrinter;
        }

        public CheckoutQuoteDto GetQuote(OrderDto order)
        {
            if ((order.Status != OrderStatusDto.Created && order.Status != OrderStatusDto.Unpaid) || order.Items.Count == 0)
            {
                throw new CheckoutException(CheckoutErrorCode.EmptyCart);
            }
            return CalculateQuote(order);
        }

        public PaymentResultDto Pay(OrderDto order, CheckoutQuoteDto quote, PaymentType type, bool useBonus, CardDetailsDto card, bool needReceipt)
        {
            if (order.Status != OrderStatusDto.Unpaid)
            {
                throw new CheckoutException(CheckoutErrorCode.OrderNotAwaitingPayment);
            }

            CheckoutQuoteDto current = CalculateQuote(order);
            if (current.Total != quote.Total || current.Discount != quote.Discount ||
                current.AvailableBonus != quote.AvailableBonus)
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

            PaymentResultDto result;
            db.BeginTransaction();
            try
            {
                // Проверяем сумму и списываем бонусы в одной транзакции.
                CheckoutQuoteDto currentInTransaction = CalculateQuote(order);
                if (currentInTransaction.Total != quote.Total || currentInTransaction.Discount != quote.Discount ||
                    currentInTransaction.AvailableBonus < bonus)
                {
                    throw new CheckoutException(CheckoutErrorCode.QuoteChanged);
                }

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
                    totalamount = quote.Total,
                    discountamount = quote.Discount
                };
                db.Orders.Create(orderEntity);
                db.Save();

                var itemEntities = new List<tableorderitem>();
                foreach (OrderItemDto item in order.Items)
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

                for (int i = 0; i < order.Items.Count; i++)
                {
                    db.Orders.SaveOrderItemIngredients(itemEntities[i].id, order.Items[i].Ingredients);
                }
                db.Commit();

                result = new PaymentResultDto { OrderId = orderEntity.id };
                if (needReceipt)
                {
                    ReceiptDto receipt = BuildReceipt(order, orderEntity.id, quote, type, bonus, paidAt);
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
            OrderStatusDto next = OrderStatusRules.Next(expected);
            if (!db.Orders.TryChangeOrderStatus(administratorLogin, id, expected, next))
            {
                throw new CheckoutException(CheckoutErrorCode.OrderStatusChanged);
            }
        }

        private CheckoutQuoteDto CalculateQuote(OrderDto order)
        {
            CustomerBenefitsDto benefits = db.Orders.GetCustomerBenefits(order.CustomerLogin);
            decimal subtotal = order.Items.Sum(item => item.Total);
            decimal discount = Math.Round(subtotal * benefits.DiscountPercent / 100m, 2, MidpointRounding.AwayFromZero);
            return new CheckoutQuoteDto
            {
                Discount = discount,
                Total = subtotal - discount,
                AvailableBonus = benefits.BonusBalance
            };
        }

        private static ReceiptDto BuildReceipt(OrderDto order, int orderId, CheckoutQuoteDto quote, PaymentType type, decimal bonus, DateTime paidAt)
        {
            var receipt = new ReceiptDto
            {
                OrderId = orderId,
                DateTime = paidAt,
                CustomerLogin = order.CustomerLogin,
                Subtotal = quote.Total + quote.Discount,
                Discount = quote.Discount,
                Total = quote.Total
            };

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
