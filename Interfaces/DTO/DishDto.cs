using System.Collections.Generic;
using System.Linq;
using CafeSelfService.DomainModel;

namespace CafeSelfService.DTO
{
    // Данные блюда для отображения; цены со скидкой заполняет BLL.
    public class DishDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountAmount { get; set; }
        public bool HasDiscount { get; set; }
        public decimal FinalPrice { get; set; }
        public string ImagePath { get; set; }
        public bool HasImage { get; set; }
        public List<DishIngredientDto> Ingredients { get; set; }

        public DishDto()
        {
            Ingredients = new List<DishIngredientDto>();
        }

        public DishDto(tabledish dish) : this()
        {
            Id = dish.id;
            Name = dish.name;
            Description = dish.description;
            Category = dish.category;
            Price = dish.price;
            FinalPrice = dish.price;
            if (dish.Ingredients != null)
            {
                foreach (tabledishingredient row in dish.Ingredients.OrderBy(i => i.name_ingredient))
                {
                    Ingredients.Add(new DishIngredientDto
                    {
                        Name = row.name_ingredient,
                        Quantity = row.quantity,
                        Unit = row.Ingredient == null ? null : row.Ingredient.unit
                    });
                }
            }
        }

    }
}
