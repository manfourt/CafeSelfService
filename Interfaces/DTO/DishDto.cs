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

        public DishDto()
        {
        }

        public DishDto(tabledish dish)
        {
            Id = dish.id;
            Name = dish.name;
            Description = dish.description;
            Category = dish.category;
            Price = dish.price;
        }
    }
}
