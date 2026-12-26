using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Errors;
using CafeSelfService.Models;
using CafeSelfService.Services;

namespace CafeSelfService.ViewModels
{
    // ViewModel вкладки администратора для создания купонов.
    public class CouponCreationViewModel : INotifyPropertyChanged
    {
        private readonly IStoreModel storeModel;
        private readonly string administratorLogin;
        private readonly IDialogService dialogService;
        private string fixedPriceText = "";
        private DateTime? validUntil = DateTime.Today.AddDays(30);
        private string message = "";
        private bool hasError;

        public CouponCreationViewModel(IStoreModel storeModel, string administratorLogin, IEnumerable<DishDto> dishes, IDialogService dialogService)
        {
            if (storeModel == null)
            {
                throw new ArgumentNullException(nameof(storeModel));
            }
            if (string.IsNullOrWhiteSpace(administratorLogin))
            {
                throw new ArgumentException("Administrator login is required.", nameof(administratorLogin));
            }
            if (dishes == null)
            {
                throw new ArgumentNullException(nameof(dishes));
            }
            if (dialogService == null)
            {
                throw new ArgumentNullException(nameof(dialogService));
            }

            this.storeModel = storeModel;
            this.administratorLogin = administratorLogin;
            this.dialogService = dialogService;
            foreach (DishDto dish in dishes)
            {
                Dishes.Add(new CouponDishOptionViewModel(dish));
            }

            CreateCouponCommand = new RelayCommand(CreateCoupon);
            DeleteCouponCommand = new RelayCommand(DeleteCoupon);
            RefreshCouponsCommand = new RelayCommand(parameter => RefreshCoupons());
            RefreshCoupons();
        }

        public ObservableCollection<CouponDishOptionViewModel> Dishes { get; } = new ObservableCollection<CouponDishOptionViewModel>();
        public ObservableCollection<CouponDto> Coupons { get; } = new ObservableCollection<CouponDto>();

        public RelayCommand CreateCouponCommand { get; }
        public RelayCommand DeleteCouponCommand { get; }
        public RelayCommand RefreshCouponsCommand { get; }

        public string FixedPriceText
        {
            get { return fixedPriceText; }
            set
            {
                fixedPriceText = value ?? "";
                OnPropertyChanged();
            }
        }

        public DateTime? ValidUntil
        {
            get { return validUntil; }
            set
            {
                validUntil = value;
                OnPropertyChanged();
            }
        }

        public string Message
        {
            get { return message; }
            private set
            {
                message = value ?? "";
                OnPropertyChanged();
            }
        }

        public bool HasError
        {
            get { return hasError; }
            private set
            {
                hasError = value;
                OnPropertyChanged();
            }
        }

        public void RefreshCoupons()
        {
            Message = "";
            try
            {
                IReadOnlyList<CouponDto> coupons = storeModel.GetAllCoupons(administratorLogin);
                Coupons.Clear();
                foreach (CouponDto coupon in coupons)
                {
                    Coupons.Add(coupon);
                }
            }
            catch (CheckoutException ex)
            {
                SetMessage(UserMessageMapper.FromCheckoutError(ex.ErrorCode), true);
            }
            catch (Exception)
            {
                SetMessage("Не удалось загрузить купоны.", true);
            }
        }

        private void CreateCoupon(object parameter)
        {
            Message = "";
            decimal price;
            string normalized = FixedPriceText.Trim().Replace(',', '.');
            if (!decimal.TryParse(normalized, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out price))
            {
                SetMessage("Введите цену купона, например 299,00.", true);
                return;
            }
            if (!ValidUntil.HasValue)
            {
                SetMessage("Укажите срок действия купона.", true);
                return;
            }

            List<int> dishIds = Dishes.Where(dish => dish.IsSelected).Select(dish => dish.Dish.Id).ToList();
            try
            {
                var request = new CreateCouponDto
                {
                    FixedPrice = price,
                    ValidUntil = ValidUntil.Value.Date.AddDays(1).AddTicks(-1),
                    DishIds = dishIds
                };
                int id = storeModel.CreateCoupon(administratorLogin, request);
                FixedPriceText = "";
                ValidUntil = DateTime.Today.AddDays(30);
                foreach (CouponDishOptionViewModel dish in Dishes)
                {
                    dish.IsSelected = false;
                }
                RefreshCoupons();
                SetMessage("Купон №" + id + " создан.", false);
            }
            catch (CheckoutException ex)
            {
                SetMessage(UserMessageMapper.FromCheckoutError(ex.ErrorCode), true);
            }
            catch (Exception)
            {
                SetMessage("Не удалось создать купон. Проверьте подключение к базе данных.", true);
            }
        }

        private void SetMessage(string text, bool error)
        {
            HasError = error;
            Message = text;
        }

        private void DeleteCoupon(object parameter)
        {
            var coupon = parameter as CouponDto;
            if (coupon == null)
            {
                return;
            }
            if (!dialogService.Confirm("Удалить купон №" + coupon.Id + "?", "Удаление купона"))
            {
                return;
            }

            Message = "";
            try
            {
                storeModel.DeleteCoupon(administratorLogin, coupon.Id);
                RefreshCoupons();
                SetMessage("Купон №" + coupon.Id + " удалён.", false);
            }
            catch (CheckoutException ex)
            {
                SetMessage(UserMessageMapper.FromCheckoutError(ex.ErrorCode), true);
            }
            catch (Exception)
            {
                SetMessage("Не удалось удалить купон. Проверьте подключение к базе данных.", true);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string property = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        }
    }
}
