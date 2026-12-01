using System.Collections.Generic;
using CafeSelfService.DTO;

namespace CafeSelfService.Models
{
    // Модель кассы: блюда, корзина, оплата и заказы.
    public interface IStoreModel
    {
        List<DishDto> LoadDishes();
        OrderDto CreateOrder(string login);
        OrderDto GetCurrentOrder();
        bool CanAddDish(DishDto dish);
        OrderDto AddDish(DishDto dish);
        OrderDto RemoveItem(int dishId);
        bool CanChangeQuantity(int dishId, int quantity);
        OrderDto ChangeQuantity(int dishId, int quantity);
        CheckoutQuoteDto BeginCheckout();
        OrderDto ReturnToCart();
        PaymentResultDto ConfirmPayment(CheckoutQuoteDto quote, PaymentType type, bool useBonus, CardDetailsDto card, bool needReceipt);
        void CancelOrder();
        IReadOnlyList<OrderSummaryDto> GetOrders(string administratorLogin);
        void AdvanceOrder(string administratorLogin, int id, OrderStatusDto status);
    }
}
