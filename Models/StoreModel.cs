using System;
using System.Collections.Generic;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Services;

namespace CafeSelfService.Models
{
    public class StoreModel : IStoreModel
    {
        private readonly IDishService dishes;
        private readonly IOrderController orders;

        public StoreModel(IDishService dishes, IOrderController orders)
        {
            if (dishes == null)
            {
                throw new ArgumentNullException(nameof(dishes));
            }
            if (orders == null)
            {
                throw new ArgumentNullException(nameof(orders));
            }
            this.dishes = dishes;
            this.orders = orders;
        }

        public List<DishDto> LoadDishes()
        {
            return dishes.GetAllDishes();
        }

        public OrderDto CreateOrder(string login)
        {
            return orders.CreateOrder(login);
        }

        public OrderDto GetCurrentOrder()
        {
            return orders.GetCurrentOrder();
        }

        public bool CanAddDish(DishDto dish)
        {
            return orders.CanAddDish(dish);
        }

        public OrderDto AddDish(DishDto dish)
        {
            return orders.AddDish(dish);
        }

        public OrderDto RemoveItem(int dishId)
        {
            return orders.RemoveItem(dishId);
        }

        public bool CanChangeQuantity(int dishId, int quantity)
        {
            return orders.CanChangeQuantity(dishId, quantity);
        }

        public OrderDto ChangeQuantity(int dishId, int quantity)
        {
            return orders.ChangeQuantity(dishId, quantity);
        }

        public CheckoutQuoteDto BeginCheckout()
        {
            return orders.Pay();
        }

        public OrderDto ReturnToCart()
        {
            return orders.ReturnToCart();
        }

        public PaymentResultDto ConfirmPayment(CheckoutQuoteDto quote, PaymentType type, bool useBonus, CardDetailsDto card, bool needReceipt)
        {
            return orders.ConfirmPayment(quote, type, useBonus, card, needReceipt);
        }

        public void CancelOrder()
        {
            orders.CancelOrder();
        }

        public IReadOnlyList<OrderSummaryDto> GetOrders(string administratorLogin)
        {
            return orders.GetOrders(administratorLogin);
        }

        public void AdvanceOrder(string administratorLogin, int id, OrderStatusDto status)
        {
            orders.AdvanceOrder(administratorLogin, id, status);
        }
    }
}
