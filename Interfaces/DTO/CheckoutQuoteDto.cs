using System.Collections.Generic;

namespace CafeSelfService.DTO
{
    public class CheckoutQuoteDto
    {
        public CheckoutQuoteDto()
        {
            AutomaticDiscountLines = new List<AutomaticDiscountLineDto>();
        }

        public decimal Discount { get; set; }
        public decimal AutomaticDiscount { get; set; }
        public List<AutomaticDiscountLineDto> AutomaticDiscountLines { get; set; }
        public decimal Total { get; set; }
        public decimal AvailableBonus { get; set; }
        public int? CouponId { get; set; }
        public decimal CouponDiscount { get; set; }
    }
}
