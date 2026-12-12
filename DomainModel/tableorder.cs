using System;
using System.Collections.Generic;

namespace CafeSelfService.DomainModel
{
    // Таблица tableorder: заказ
    public class tableorder
    {
        public tableorder()
        {
            Items = new HashSet<tableorderitem>();
            Payments = new HashSet<tablepayment>();
        }

        public int id { get; set; }
        public string customer { get; set; }
        public short customer_type { get; set; }
        public int? id_coupon { get; set; }
        public DateTime datetime { get; set; }
        public short status { get; set; }
        public decimal totalamount { get; set; }
        public decimal discountamount { get; set; }

        public virtual tableuser User { get; set; }
        public virtual tablecoupon Coupon { get; set; }
        public virtual ICollection<tableorderitem> Items { get; set; }
        public virtual ICollection<tablepayment> Payments { get; set; }
    }
}
