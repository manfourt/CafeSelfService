namespace CafeSelfService.DomainModel
{
    // Таблица tabledishingredient: рецептура блюда
    public class tabledishingredient
    {
        public int id_dish { get; set; }
        public string name_ingredient { get; set; }
        public decimal quantity { get; set; }

        public virtual tabledish Dish { get; set; }
        public virtual tableingredient Ingredient { get; set; }
    }
}
