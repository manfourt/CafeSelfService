using System;

namespace CafeSelfService.DomainModel
{
    // Таблица tablecoupon: купон
    public class tablecoupon
    {
        public int id { get; set; }
        public decimal fixedprice { get; set; }
        public DateTime validuntil { get; set; }
    }
}
