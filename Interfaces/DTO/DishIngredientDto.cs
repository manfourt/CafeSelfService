namespace CafeSelfService.DTO
{
    // Ингредиент в рецептуре блюда.
    public class DishIngredientDto
    {
        public string Name { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; }
    }
}
