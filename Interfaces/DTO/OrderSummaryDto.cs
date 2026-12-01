using System;

namespace CafeSelfService.DTO
{
    public class OrderSummaryDto
    {
        public int Id { get; set; }
        public string Customer { get; set; }
        public DateTime DateTime { get; set; }
        public decimal Total { get; set; }
        public OrderStatusDto Status { get; set; }

        public bool CanAdvance { get; set; }
    }
}
