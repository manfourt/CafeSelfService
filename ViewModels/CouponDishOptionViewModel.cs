using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using CafeSelfService.DTO;

namespace CafeSelfService.ViewModels
{
    // Блюдо в форме создания купона.
    public class CouponDishOptionViewModel : INotifyPropertyChanged
    {
        private bool isSelected;

        public CouponDishOptionViewModel(DishDto dish)
        {
            if (dish == null)
            {
                throw new ArgumentNullException(nameof(dish));
            }
            Dish = dish;
        }

        public DishDto Dish { get; }

        public string DisplayText
        {
            get
            {
                return string.Format(CultureInfo.CurrentCulture, "{0} — {1:0.00} ₽", Dish.Name, Dish.Price);
            }
        }

        public bool IsSelected
        {
            get { return isSelected; }
            set
            {
                if (isSelected == value)
                {
                    return;
                }
                isSelected = value;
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
