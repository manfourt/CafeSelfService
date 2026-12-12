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

        public bool CanAddDish(DishDto dish, IReadOnlyList<OrderIngredientDto> includedIngredients)
        {
            return orders.CanAddDish(dish, includedIngredients);
        }

        public OrderDto AddDish(DishDto dish, IReadOnlyList<OrderIngredientDto> includedIngredients)
        {
            return orders.AddDish(dish, includedIngredients);
        }

        public OrderDto RemoveItem(int lineId)
        {
            return orders.RemoveItem(lineId);
        }

        public bool CanChangeQuantity(int lineId, int quantity)
        {
            return orders.CanChangeQuantity(lineId, quantity);
        }

        public OrderDto ChangeQuantity(int lineId, int quantity)
        {
            return orders.ChangeQuantity(lineId, quantity);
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
