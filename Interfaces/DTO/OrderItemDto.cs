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
        public decimal DiscountPercent { get; set; }
        public decimal DiscountAmount { get; set; }
        public bool HasDiscount
        {
            get { return DiscountPercent > 0m && DiscountAmount > 0m; }
        }
        public decimal FinalTotal
        {
            get { return Total - DiscountAmount; }
        }
        public decimal FinalPrice
        {
            get { return Quantity > 0 ? decimal.Round(FinalTotal / Quantity, 2) : Price; }
        }
        public List<OrderIngredientDto> Ingredients { get; set; }
        public List<string> ExcludedIngredients { get; set; }
    }
}
