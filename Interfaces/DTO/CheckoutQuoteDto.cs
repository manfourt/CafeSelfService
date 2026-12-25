namespace CafeSelfService.DTO
{
    public class CheckoutQuoteDto
    {
        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public decimal AvailableBonus { get; set; }
        public int? CouponId { get; set; }
        public decimal CouponDiscount { get; set; }
    }
}
