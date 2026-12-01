using System;

namespace CafeSelfService.DomainModel
{
    // Таблица tableorder: заказ
    public class tableorder
    {
        public int id { get; set; }
        public string customer { get; set; }
        public short customer_type { get; set; }
        public int? id_coupon { get; set; }
        public DateTime datetime { get; set; }
        public short status { get; set; }
        public decimal totalamount { get; set; }
        public decimal discountamount { get; set; }
    }
}
