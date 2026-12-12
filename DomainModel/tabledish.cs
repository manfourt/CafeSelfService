using System.Collections.Generic;

namespace CafeSelfService.DomainModel
{
    // Таблица tabledish: блюдо меню
    public class tabledish
    {
        public tabledish()
        {
            Ingredients = new HashSet<tabledishingredient>();
            CouponItems = new HashSet<tablecoupondish>();
            OrderItems = new HashSet<tableorderitem>();
        }

        public int id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string category { get; set; }
        public decimal price { get; set; }

        // Рецептура блюда.
        public virtual ICollection<tabledishingredient> Ingredients { get; set; }
        // Купоны, в состав которых входит блюдо.
        public virtual ICollection<tablecoupondish> CouponItems { get; set; }
        // Позиции заказов с этим блюдом.
        public virtual ICollection<tableorderitem> OrderItems { get; set; }
    }
}
