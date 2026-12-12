using System.Collections.Generic;
using System.Linq;
using CafeSelfService.DomainModel;

namespace CafeSelfService.DTO
{
    public class DishDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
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
            if (dish.Ingredients != null)
            {
                foreach (tabledishingredient row in dish.Ingredients.OrderBy(i => i.name_ingredient))
                {
                    Ingredients.Add(new DishIngredientDto
                    {
                        DishId = dish.id,
                        Name = row.name_ingredient,
                        Quantity = row.quantity,
                        Unit = row.Ingredient == null ? null : row.Ingredient.unit
                    });
                }
            }
        }
    }
}
