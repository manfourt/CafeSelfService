using System.Collections.Generic;
using CafeSelfService.DTO;

namespace CafeSelfService.Interfaces.Services
{
    // Работа с текущим заказом.
    public interface IOrderController
    {
        OrderDto CreateOrder(string login);
        OrderDto GetCurrentOrder();
        bool CanAddDish(DishDto dish);
        OrderDto AddDish(DishDto dish);
        OrderDto RemoveItem(int dishId);
        bool CanChangeQuantity(int dishId, int quantity);
        OrderDto ChangeQuantity(int dishId, int quantity);
        CheckoutQuoteDto Pay();
        OrderDto ReturnToCart();
        PaymentResultDto ConfirmPayment(CheckoutQuoteDto quote, PaymentType type, bool useBonus, CardDetailsDto card, bool needReceipt);
        void CancelOrder();
        IReadOnlyList<OrderSummaryDto> GetOrders(string administratorLogin);
        void AdvanceOrder(string administratorLogin, int id, OrderStatusDto status);
    }
}
