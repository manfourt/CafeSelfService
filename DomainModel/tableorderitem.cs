using System.Collections.Generic;

namespace CafeSelfService.DomainModel
{
    // Таблица tableorderitem: позиция заказа
    public class tableorderitem
    {
        public tableorderitem()
        {
            Ingredients = new HashSet<tableorderitemingredient>();
        }

        public int id { get; set; }
        public int id_order { get; set; }
        public int id_dish { get; set; }
        public int quantity { get; set; }
        public decimal price { get; set; }

        public virtual tableorder Order { get; set; }
        public virtual tabledish Dish { get; set; }
        public virtual ICollection<tableorderitemingredient> Ingredients { get; set; }
    }
}
