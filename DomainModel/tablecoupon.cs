using System;
using System.Collections.Generic;

namespace CafeSelfService.DomainModel
{
    // Таблица tablecoupon: купон
    public class tablecoupon
    {
        public tablecoupon()
        {
            Dishes = new HashSet<tablecoupondish>();
            Orders = new HashSet<tableorder>();
        }

        public int id { get; set; }
        public decimal fixedprice { get; set; }
        public DateTime validuntil { get; set; }

        // Блюда, входящие в купон.
        public virtual ICollection<tablecoupondish> Dishes { get; set; }
        // Заказы, в которых использован купон.
        public virtual ICollection<tableorder> Orders { get; set; }
    }
}
