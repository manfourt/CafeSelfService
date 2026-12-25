using System;
using System.Collections.Generic;

namespace CafeSelfService.DTO
{
    public class OrderDto
    {
        public OrderDto()
        {
            Items = new List<OrderItemDto>();
        }

        public int Id { get; set; }
        public string CustomerLogin { get; set; }
        public DateTime DateTime { get; set; }
        public OrderStatusDto Status { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public int ItemCount { get; set; }
        public List<OrderItemDto> Items { get; set; }
        public CouponDto Coupon { get; set; }
    }
}
