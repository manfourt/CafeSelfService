namespace CafeSelfService.DTO
{
    // Ингредиент в рецептуре блюда.
    public class DishIngredientDto
    {
        public int DishId { get; set; }
        public string Name { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; }
    }
}
