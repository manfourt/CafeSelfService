using System.Collections.Generic;
using CafeSelfService.DTO;

namespace CafeSelfService.Interfaces.Services
{
    // Работа с текущим заказом.
    public interface IOrderController
    {
        OrderDto CreateOrder(string login);
        OrderDto GetCurrentOrder();
        bool CanAddDish(DishDto dish, IReadOnlyList<OrderIngredientDto> includedIngredients);
        OrderDto AddDish(DishDto dish, IReadOnlyList<OrderIngredientDto> includedIngredients);
        OrderDto RemoveItem(int lineId);
        bool CanChangeQuantity(int lineId, int quantity);
        OrderDto ChangeQuantity(int lineId, int quantity);
        OrderDto AddCoupon(int couponId);
        OrderDto RemoveCoupon();
        CheckoutQuoteDto Pay();
        IReadOnlyList<DishDiscountPreviewDto> GetActiveDiscounts(string customerLogin);
        OrderDto ReturnToCart();
        PaymentResultDto ConfirmPayment(CheckoutQuoteDto quote, PaymentType type, bool useBonus, CardDetailsDto card, bool needReceipt);
        void CancelOrder();
        IReadOnlyList<OrderSummaryDto> GetOrders(string administratorLogin);
        void AdvanceOrder(string administratorLogin, int id, OrderStatusDto status);
    }
}
