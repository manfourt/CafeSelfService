namespace CafeSelfService.DTO
{
    // Ингредиент, который остаётся в позиции заказа.
    public class OrderIngredientDto
    {
        public string Name { get; set; }
        public decimal Quantity { get; set; }
    }
}
