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
        OrderStatusChanged,
        CouponAccessDenied,
        CouponInvalidPrice,
        CouponInvalidValidUntil,
        CouponEmptyComposition,
        CouponDishNotFound,
        CouponPriceTooHigh,
        CouponNotFound,
        CouponExpired
    }
}
