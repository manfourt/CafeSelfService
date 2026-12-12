using System.Collections.Generic;

namespace CafeSelfService.DomainModel
{
    // Таблица tableingredient: ингредиент
    public class tableingredient
    {
        public tableingredient()
        {
            Dishes = new HashSet<tabledishingredient>();
            OrderItemIngredients = new HashSet<tableorderitemingredient>();
        }

        public string name { get; set; }
        public string unit { get; set; }
        public decimal priceperunit { get; set; }

        // Блюда, в которых используются ингредиенты.
        public virtual ICollection<tabledishingredient> Dishes { get; set; }
        // Снимки ингредиентов в оплаченных заказах.
        public virtual ICollection<tableorderitemingredient> OrderItemIngredients { get; set; }
    }
}
