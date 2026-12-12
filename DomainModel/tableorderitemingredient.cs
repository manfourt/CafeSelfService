namespace CafeSelfService.DomainModel
{
    // Таблица tableorderitemingredient: снимок состава позиции заказа
    public class tableorderitemingredient
    {
        public int id_order_item { get; set; }
        public string name_ingredient { get; set; }
        public decimal quantity { get; set; }

        public virtual tableorderitem OrderItem { get; set; }
        public virtual tableingredient Ingredient { get; set; }
    }
}
