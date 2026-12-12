using System.Collections.Generic;

namespace CafeSelfService.DomainModel
{
    // Таблица tableuser: пользователь (клиент или администратор)
    public class tableuser
    {
        public tableuser()
        {
            Orders = new HashSet<tableorder>();
            Discounts = new HashSet<tablediscount>();
        }

        public string login { get; set; }
        public long passwordhash1 { get; set; }
        public long passwordhash2 { get; set; }
        public string name { get; set; }
        public string phone1 { get; set; }
        public string phone2 { get; set; }
        public short type { get; set; }
        public decimal? bonusbalance { get; set; }

        public virtual ICollection<tableorder> Orders { get; set; }
        public virtual ICollection<tablediscount> Discounts { get; set; }
    }
}
