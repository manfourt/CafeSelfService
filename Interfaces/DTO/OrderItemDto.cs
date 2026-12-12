using System.Collections.Generic;

namespace CafeSelfService.DTO
{
    public class OrderItemDto
    {
        public OrderItemDto()
        {
            Ingredients = new List<OrderIngredientDto>();
            ExcludedIngredients = new List<string>();
        }

        public int LineId { get; set; }
        public int DishId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
        public List<OrderIngredientDto> Ingredients { get; set; }
        public List<string> ExcludedIngredients { get; set; }
    }
}
