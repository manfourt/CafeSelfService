using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using CafeSelfService.DTO;

namespace CafeSelfService.ViewModels
{
    // Ингредиент в окне выбора состава блюда.
    public class IngredientOptionViewModel : INotifyPropertyChanged
    {
        private bool isIncluded = true;

        public IngredientOptionViewModel(DishIngredientDto ingredient)
        {
            if (ingredient == null)
            {
                throw new ArgumentNullException(nameof(ingredient));
            }
            Name = ingredient.Name;
            Quantity = ingredient.Quantity;
            Unit = ingredient.Unit ?? "";
        }

        public string Name { get; }
        public decimal Quantity { get; }
        public string Unit { get; }

        public string DisplayText
        {
            get
            {
                return string.Format(CultureInfo.CurrentCulture, "{0} — {1:0.###} {2}", Name, Quantity, Unit).TrimEnd();
            }
        }

        public bool IsIncluded
        {
            get { return isIncluded; }
            set
            {
                if (isIncluded == value)
                {
                    return;
                }
                isIncluded = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string property = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        }
    }
}
