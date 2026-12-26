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
        ManagementAccessDenied,
        CouponAccessDenied,
        CouponInvalidPrice,
        CouponInvalidValidUntil,
        CouponEmptyComposition,
        CouponDishNotFound,
        CouponPriceTooHigh,
        CouponNotFound,
        CouponExpired,
        StatisticsAccessDenied,
        StatisticsInvalidPeriod
    }
}
