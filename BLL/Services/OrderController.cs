using System;
using System.Collections.Generic;
using System.Linq;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Services;

namespace CafeSelfService.BLL.Services
{
    // Корзина и изменение статусов заказа.
    public class OrderController : IOrderController
    {
        private const int MinimumQuantity = 1;
        private const int MaximumQuantity = 100;

        private readonly ICheckoutService checkout;
        private readonly ICouponService coupons;
        private readonly IPricingService pricing;
        private readonly List<OrderItemDto> items = new List<OrderItemDto>();
        private string customerLogin;
        private DateTime createdAt;
        private OrderStatusDto status;
        private int orderId;
        private int nextLineId;
        private decimal discountAmount;
        private bool hasOrder;
        private CouponDto appliedCoupon;

        public OrderController(ICheckoutService checkout, ICouponService coupons, IPricingService pricing)
        {
            this.checkout = checkout;
            this.coupons = coupons;
            this.pricing = pricing;
        }

        public OrderDto CreateOrder(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
            {
                throw new ArgumentException("Customer login is required.", nameof(login));
            }

            items.Clear();
            customerLogin = login;
            createdAt = DateTime.Now;
            status = OrderStatusDto.Created;
            orderId = 0;
            nextLineId = 1;
            discountAmount = 0m;
            appliedCoupon = null;
            hasOrder = true;
            return ToDto();
        }

        public OrderDto GetCurrentOrder()
        {
            EnsureOrderExists();
            return ToDto();
        }

        public bool CanAddDish(DishDto dish, IReadOnlyList<OrderIngredientDto> includedIngredients)
        {
            if (!hasOrder || dish == null || status != OrderStatusDto.Created)
            {
                return false;
            }

            List<OrderIngredientDto> composition;
            List<string> excluded;
            if (!TryGetComposition(dish, includedIngredients, out composition, out excluded))
            {
                return false;
            }

            OrderItemDto existing = FindMatchingItem(dish.Id, composition);
            return existing == null || existing.Quantity < MaximumQuantity;
        }

        public OrderDto AddDish(DishDto dish, IReadOnlyList<OrderIngredientDto> includedIngredients)
        {
            EnsureOrderExists();
            if (dish == null)
            {
                throw new ArgumentNullException(nameof(dish));
            }
            EnsureEditable();

            List<OrderIngredientDto> composition;
            List<string> excluded;
            if (!TryGetComposition(dish, includedIngredients, out composition, out excluded))
            {
                throw new ArgumentException("Dish composition is invalid.", nameof(includedIngredients));
            }

            OrderItemDto existing = FindMatchingItem(dish.Id, composition);
            if (existing == null)
            {
                if (dish.Id <= 0 || dish.Price <= 0)
                {
                    throw new ArgumentException("Dish must have a positive identifier and price.", nameof(dish));
                }
                items.Add(new OrderItemDto
                {
                    LineId = nextLineId++,
                    DishId = dish.Id,
                    Name = dish.Name,
                    Price = dish.Price,
                    Quantity = 1,
                    Total = dish.Price,
                    Ingredients = composition,
                    ExcludedIngredients = excluded
                });
            }
            else
            {
                if (existing.Quantity >= MaximumQuantity)
                {
                    throw new InvalidOperationException("Maximum quantity is 100.");
                }
                existing.Quantity++;
                existing.Total = existing.Price * existing.Quantity;
            }
            return ToDto();
        }

        public OrderDto RemoveItem(int lineId)
        {
            EnsureOrderExists();
            EnsureEditable();
            OrderItemDto item = items.FirstOrDefault(i => i.LineId == lineId);
            if (item != null)
            {
                items.Remove(item);
            }
            return ToDto();
        }

        public bool CanChangeQuantity(int lineId, int quantity)
        {
            if (!hasOrder || status != OrderStatusDto.Created)
            {
                return false;
            }
            OrderItemDto item = items.FirstOrDefault(i => i.LineId == lineId);
            return item != null && quantity >= MinimumQuantity && quantity <= MaximumQuantity;
        }

        public OrderDto ChangeQuantity(int lineId, int quantity)
        {
            EnsureOrderExists();
            EnsureEditable();
            OrderItemDto item = items.FirstOrDefault(i => i.LineId == lineId);
            if (item == null)
            {
                throw new ArgumentException("The item does not belong to the order.", nameof(lineId));
            }
            if (quantity < MinimumQuantity || quantity > MaximumQuantity)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be between 1 and 100.");
            }
            item.Quantity = quantity;
            item.Total = item.Price * item.Quantity;
            return ToDto();
        }

        public OrderDto AddCoupon(int couponId)
        {
            EnsureOrderExists();
            EnsureEditable();
            appliedCoupon = coupons.GetCouponForOrder(couponId);
            return ToDto();
        }

        public OrderDto RemoveCoupon()
        {
            EnsureOrderExists();
            EnsureEditable();
            appliedCoupon = null;
            return ToDto();
        }

        public CheckoutQuoteDto Pay()
        {
            EnsureOrderExists();
            CheckoutQuoteDto quote = checkout.GetQuote(ToDto());
            status = OrderStatusDto.Unpaid;
            return quote;
        }

        public OrderDto ReturnToCart()
        {
            EnsureOrderExists();
            EnsureUnpaid();
            status = OrderStatusDto.Created;
            return ToDto();
        }

        public PaymentResultDto ConfirmPayment(CheckoutQuoteDto quote, PaymentType type, bool useBonus, CardDetailsDto card, bool needReceipt)
        {
            EnsureOrderExists();
            PaymentResultDto result = checkout.Pay(ToDto(), quote, type, useBonus, card, needReceipt);
            orderId = result.OrderId;
            discountAmount = quote.Discount;
            status = OrderStatusDto.Paid;
            return result;
        }

        public void CancelOrder()
        {
            EnsureOrderExists();
            EnsureUnpaid();
            status = OrderStatusDto.Cancelled;
        }

        public IReadOnlyList<OrderSummaryDto> GetOrders(string administratorLogin)
        {
            return checkout.GetOrders(administratorLogin);
        }

        public void AdvanceOrder(string administratorLogin, int id, OrderStatusDto status)
        {
            checkout.AdvanceOrder(administratorLogin, id, status);
        }

        private OrderItemDto FindMatchingItem(int dishId, List<OrderIngredientDto> composition)
        {
            return items.FirstOrDefault(item => item.DishId == dishId && SameComposition(item.Ingredients, composition));
        }

        private static bool SameComposition(List<OrderIngredientDto> left, List<OrderIngredientDto> right)
        {
            if (left == null || right == null || left.Count != right.Count)
            {
                return false;
            }
            for (int i = 0; i < left.Count; i++)
            {
                if (!string.Equals(left[i].Name, right[i].Name, StringComparison.Ordinal))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool TryGetComposition(DishDto dish, IReadOnlyList<OrderIngredientDto> includedIngredients,
            out List<OrderIngredientDto> composition, out List<string> excluded)
        {
            composition = new List<OrderIngredientDto>();
            excluded = new List<string>();
            List<DishIngredientDto> recipe = dish.Ingredients ?? new List<DishIngredientDto>();
            HashSet<string> recipeNames = new HashSet<string>(recipe.Select(i => i.Name), StringComparer.Ordinal);
            HashSet<string> includedNames = new HashSet<string>(StringComparer.Ordinal);

            if (includedIngredients != null)
            {
                foreach (OrderIngredientDto ingredient in includedIngredients)
                {
                    if (ingredient == null || string.IsNullOrWhiteSpace(ingredient.Name) ||
                        !recipeNames.Contains(ingredient.Name) || !includedNames.Add(ingredient.Name))
                    {
                        return false;
                    }
                }
            }

            if (recipe.Count > 0 && includedNames.Count == 0)
            {
                return false;
            }

            foreach (DishIngredientDto ingredient in recipe)
            {
                if (includedNames.Contains(ingredient.Name))
                {
                    composition.Add(new OrderIngredientDto { Name = ingredient.Name, Quantity = ingredient.Quantity });
                }
                else
                {
                    excluded.Add(ingredient.Name);
                }
            }
            return true;
        }

        private void EnsureOrderExists()
        {
            if (!hasOrder)
            {
                throw new InvalidOperationException("Order session has not been created.");
            }
        }

        private void EnsureEditable()
        {
            if (status != OrderStatusDto.Created)
            {
                throw new InvalidOperationException("Only a new order can be modified.");
            }
        }

        private void EnsureUnpaid()
        {
            if (status != OrderStatusDto.Unpaid)
            {
                throw new InvalidOperationException("The order must be awaiting payment.");
            }
        }

        private OrderDto ToDto()
        {
            decimal couponPrice = appliedCoupon == null ? 0m : appliedCoupon.FixedPrice;
            int couponDishCount = appliedCoupon == null ? 0 : appliedCoupon.Dishes.Count;
            decimal total = items.Sum(item => item.Total) + couponPrice - discountAmount;
            var dto = new OrderDto
            {
                Id = orderId,
                CustomerLogin = customerLogin,
                DateTime = createdAt,
                Status = status,
                TotalAmount = total,
                ItemCount = items.Sum(item => item.Quantity) + couponDishCount,
                Coupon = appliedCoupon,
                Items = items.Select(item => new OrderItemDto
                {
                    LineId = item.LineId,
                    DishId = item.DishId,
                    Name = item.Name,
                    Price = item.Price,
                    Quantity = item.Quantity,
                    Total = item.Total,
                    Ingredients = item.Ingredients.Select(i => new OrderIngredientDto
                    {
                        Name = i.Name,
                        Quantity = i.Quantity
                    }).ToList(),
                    ExcludedIngredients = item.ExcludedIngredients.ToList()
                }).ToList()
            };
            if (status == OrderStatusDto.Created || status == OrderStatusDto.Unpaid)
            {
                pricing.ApplyOrderPricing(customerLogin, dto);
            }
            else
            {
                dto.AutomaticDiscountAmount = 0m;
                dto.PayableTotal = dto.TotalAmount;
                dto.HasDiscount = false;
            }
            return dto;
        }
    }
}
