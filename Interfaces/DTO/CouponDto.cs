using System;
using System.Collections.Generic;

namespace CafeSelfService.DTO
{
    public class CouponDto
    {
        public int Id { get; set; }
        public decimal FixedPrice { get; set; }
        public DateTime ValidUntil { get; set; }
        public List<DishDto> Dishes { get; set; }

        public CouponDto()
        {
            Dishes = new List<DishDto>();
        }
    }
}
