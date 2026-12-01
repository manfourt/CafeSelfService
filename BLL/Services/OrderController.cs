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
        private readonly List<OrderItemDto> items = new List<OrderItemDto>();
        private string customerLogin;
        private DateTime createdAt;
        private OrderStatusDto status;
        private int orderId;
        private decimal discountAmount;
        private bool hasOrder;

        public OrderController(ICheckoutService checkout)
        {
            this.checkout = checkout;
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
            discountAmount = 0m;
            hasOrder = true;
            return ToDto();
        }

        public OrderDto GetCurrentOrder()
        {
            EnsureOrderExists();
            return ToDto();
        }

        public bool CanAddDish(DishDto dish)
        {
            if (!hasOrder || dish == null || status != OrderStatusDto.Created)
            {
                return false;
            }
            OrderItemDto existing = items.FirstOrDefault(item => item.DishId == dish.Id);
            return existing == null || existing.Quantity < MaximumQuantity;
        }

        public OrderDto AddDish(DishDto dish)
        {
            EnsureOrderExists();
            if (dish == null)
            {
                throw new ArgumentNullException(nameof(dish));
            }
            EnsureEditable();

            OrderItemDto existing = items.FirstOrDefault(item => item.DishId == dish.Id);
            if (existing == null)
            {
                if (dish.Id <= 0 || dish.Price <= 0)
                {
                    throw new ArgumentException("Dish must have a positive identifier and price.", nameof(dish));
                }
                items.Add(new OrderItemDto
                {
                    DishId = dish.Id,
                    Name = dish.Name,
                    Price = dish.Price,
                    Quantity = 1,
                    Total = dish.Price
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

        public OrderDto RemoveItem(int dishId)
        {
            EnsureOrderExists();
            EnsureEditable();
            OrderItemDto item = items.FirstOrDefault(i => i.DishId == dishId);
            if (item != null)
            {
                items.Remove(item);
            }
            return ToDto();
        }

        public bool CanChangeQuantity(int dishId, int quantity)
        {
            if (!hasOrder || status != OrderStatusDto.Created)
            {
                return false;
            }
            OrderItemDto item = items.FirstOrDefault(i => i.DishId == dishId);
            return item != null && quantity >= MinimumQuantity && quantity <= MaximumQuantity;
        }

        public OrderDto ChangeQuantity(int dishId, int quantity)
        {
            EnsureOrderExists();
            EnsureEditable();
            OrderItemDto item = items.FirstOrDefault(i => i.DishId == dishId);
            if (item == null)
            {
                throw new ArgumentException("The item does not belong to the order.", nameof(dishId));
            }
            if (quantity < MinimumQuantity || quantity > MaximumQuantity)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be between 1 and 100.");
            }
            item.Quantity = quantity;
            item.Total = item.Price * item.Quantity;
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
            decimal total = items.Sum(item => item.Total) - discountAmount;
            return new OrderDto
            {
                Id = orderId,
                CustomerLogin = customerLogin,
                DateTime = createdAt,
                Status = status,
                DiscountAmount = discountAmount,
                TotalAmount = total,
                ItemCount = items.Sum(item => item.Quantity),
                Items = items.Select(item => new OrderItemDto
                {
                    DishId = item.DishId,
                    Name = item.Name,
                    Price = item.Price,
                    Quantity = item.Quantity,
                    Total = item.Total
                }).ToList()
            };
        }
    }
}
