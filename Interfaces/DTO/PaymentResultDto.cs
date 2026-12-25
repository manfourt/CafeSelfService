using System;
using System.Collections.Generic;

namespace CafeSelfService.DTO
{
    // Данные чека и результат оплаты.
    public class ReceiptDto
    {
        public ReceiptDto()
        {
            Items = new List<ReceiptItemDto>();
            Payments = new List<ReceiptPaymentDto>();
            CouponItems = new List<string>();
            AutomaticDiscountLines = new List<AutomaticDiscountLineDto>();
        }

        public int OrderId { get; set; }
        public DateTime DateTime { get; set; }
        public string CustomerLogin { get; set; }
        public List<ReceiptItemDto> Items { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal AutomaticDiscount { get; set; }
        public List<AutomaticDiscountLineDto> AutomaticDiscountLines { get; set; }
        public decimal Total { get; set; }
        public List<ReceiptPaymentDto> Payments { get; set; }
        public int? CouponId { get; set; }
        public decimal CouponPrice { get; set; }
        public List<string> CouponItems { get; set; }
        public decimal BonusSpent { get; set; }
        public decimal AccruedBonus { get; set; }
        public decimal? BonusBalanceAfter { get; set; }
    }

    public class ReceiptItemDto
    {
        public ReceiptItemDto()
        {
            ExcludedIngredients = new List<string>();
        }

        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }
        public List<string> ExcludedIngredients { get; set; }
    }

    public class ReceiptPaymentDto
    {
        public PaymentType Type { get; set; }
        public decimal Amount { get; set; }
    }

    public class ReceiptPrintResultDto
    {
        public bool Success { get; set; }
        public string FilePath { get; set; }
    }

    public class PaymentResultDto
    {
        public int OrderId { get; set; }
        public decimal BonusSpent { get; set; }
        public decimal AccruedBonus { get; set; }
        public decimal? BonusBalanceAfter { get; set; }
        public ReceiptPrintResultDto Receipt { get; set; }
    }
}
