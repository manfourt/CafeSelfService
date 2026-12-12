using System;

namespace CafeSelfService.DomainModel
{
    // Таблица tablepayment: платёж по заказу
    public class tablepayment
    {
        public int id { get; set; }
        public int id_order { get; set; }
        public decimal amount { get; set; }
        public DateTime datetime { get; set; }
        public short type { get; set; }

        public virtual tableorder Order { get; set; }
    }
}
