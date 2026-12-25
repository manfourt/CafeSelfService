using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CafeSelfService.DomainModel;

namespace CafeSelfService.DTO
{
    public class DishDto : INotifyPropertyChanged
    {
        private decimal discountPercent;
        private decimal discountAmount;

        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountPercent
        {
            get { return discountPercent; }
            set
            {
                if (discountPercent == value)
                {
                    return;
                }
                discountPercent = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasDiscount));
            }
        }
        public decimal DiscountAmount
        {
            get { return discountAmount; }
            set
            {
                if (discountAmount == value)
                {
                    return;
                }
                discountAmount = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FinalPrice));
                OnPropertyChanged(nameof(HasDiscount));
            }
        }
        public bool HasDiscount
        {
            get { return DiscountPercent > 0m && DiscountAmount > 0m; }
        }
        public decimal FinalPrice
        {
            get { return Price - DiscountAmount; }
        }
        public List<DishIngredientDto> Ingredients { get; set; }
        public event PropertyChangedEventHandler PropertyChanged;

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

        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
