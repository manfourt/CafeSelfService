using System;
using System.Collections.Generic;

namespace CafeSelfService.DTO
{
    public class CreateCouponDto
    {
        public CreateCouponDto()
        {
            DishIds = new List<int>();
        }

        public decimal FixedPrice { get; set; }
        public DateTime ValidUntil { get; set; }
        public List<int> DishIds { get; set; }
    }
}
