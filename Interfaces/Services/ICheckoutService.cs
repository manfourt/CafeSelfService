using System.Collections.Generic;
using CafeSelfService.DTO;

namespace CafeSelfService.Interfaces.Services
{
    // Операции оформления и оплаты заказа.
    public interface ICheckoutService
    {
        CheckoutQuoteDto GetQuote(OrderDto order);
        IReadOnlyList<DishDiscountPreviewDto> GetActiveDiscounts(string customerLogin);
        PaymentResultDto Pay(OrderDto order, CheckoutQuoteDto quote, PaymentType type, bool useBonus, CardDetailsDto card, bool needReceipt);
        IReadOnlyList<OrderSummaryDto> GetOrders(string administratorLogin);
        void AdvanceOrder(string administratorLogin, int id, OrderStatusDto expected);
    }
}
