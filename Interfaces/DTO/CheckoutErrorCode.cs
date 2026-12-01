namespace CafeSelfService.DTO
{
    public enum CheckoutErrorCode
    {
        None,
        EmptyCart,
        OrderNotAwaitingPayment,
        QuoteChanged,
        InsufficientBonuses,
        PaymentDeclined,
        OrderStatusChanged
    }
}
