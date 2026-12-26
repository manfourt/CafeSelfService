using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using System.Windows.Input;
using CafeSelfService.Configuration;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Errors;
using CafeSelfService.Models;
using CafeSelfService.Services;

namespace CafeSelfService.ViewModels
{
    public class ApplicationViewModel : INotifyPropertyChanged
    {
        private readonly IStoreModel storeModel;
        private readonly IDialogService dialogService;
        private readonly DemoPaymentOptions demoPaymentOptions;
        private DishDto selectedDish;
        private bool isCartDishPreview;
        private string searchText = "";
        private string currentSection = "Меню";
        private OrderDto currentOrder;
        private CouponCreationViewModel couponCreation;
        private decimal bonusBalance;

        public ICollectionView MenuItems { get; }
        public RelayCommand NavigateCommand { get; }
        public RelayCommand CloseDishCommand { get; }
        public RelayCommand AddToCartCommand { get; }
        public RelayCommand OpenCartItemCommand { get; }
        public RelayCommand RemoveFromCartCommand { get; }
        public RelayCommand IncreaseQuantityCommand { get; }
        public RelayCommand DecreaseQuantityCommand { get; }
        public RelayCommand RefreshOrdersCommand { get; }
        public RelayCommand AdvanceOrderCommand { get; }
        public RelayCommand OpenCheckoutCommand { get; }
        public RelayCommand AddCouponCommand { get; }
        public RelayCommand RemoveCouponCommand { get; }
        public IReadOnlyList<OrderSummaryDto> Orders { get; private set; }
        public StatisticsViewModel Statistics { get; }

        public string SearchText
        {
            get { return searchText; }
            set
            {
                searchText = value ?? "";
                OnPropertyChanged();
                MenuItems.Refresh();
                OnPropertyChanged(nameof(EmptyMenuMessage));
                OnPropertyChanged(nameof(HasNoResults));
            }
        }

        public string EmptyMenuMessage
        {
            get
            {
                return string.IsNullOrWhiteSpace(SearchText) ? "Меню пока пусто" : "По вашему запросу ничего не найдено";
            }
        }

        public bool HasNoResults
        {
            get { return MenuItems.IsEmpty && string.IsNullOrEmpty(StatusMessage); }
        }

        public string CurrentSection
        {
            get { return currentSection; }
            private set
            {
                currentSection = value;
                OnPropertyChanged();
            }
        }

        public OrderDto CurrentOrder
        {
            get { return currentOrder; }
            private set
            {
                currentOrder = value;
                OnPropertyChanged();
            }
        }

        // Эффективный доступ к разделам администратора: администратор или привилегированный клиент.
        public bool IsAdministrator { get; }
        // Бонусный счёт есть только у клиентских аккаунтов, включая привилегированных.
        public bool HasBonusAccount { get; }
        public bool IsCustomer
        {
            get { return HasBonusAccount; }
        }

        public decimal BonusBalance
        {
            get { return bonusBalance; }
            private set
            {
                if (bonusBalance == value)
                {
                    return;
                }
                bonusBalance = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<OrderItemDto> CartItems { get; } = new ObservableCollection<OrderItemDto>();
        public ObservableCollection<IngredientOptionViewModel> SelectedIngredients { get; } = new ObservableCollection<IngredientOptionViewModel>();
        public ObservableCollection<CouponDto> AvailableCoupons { get; } = new ObservableCollection<CouponDto>();

        public CouponCreationViewModel CouponCreation
        {
            get { return couponCreation; }
            private set
            {
                couponCreation = value;
                OnPropertyChanged();
            }
        }

        public bool HasDishDetails
        {
            get { return SelectedDish != null; }
        }

        public bool IsCartDishPreview
        {
            get { return isCartDishPreview; }
        }

        public bool CanAddSelectedDishToCart
        {
            get { return SelectedDish != null && !isCartDishPreview; }
        }

        public bool CanEditSelectedIngredients
        {
            get { return SelectedDish != null && !isCartDishPreview; }
        }

        public bool ShowIngredientError
        {
            get { return CanEditSelectedIngredients && !HasSelectedIngredients; }
        }

        public bool HasSelectedIngredients
        {
            get { return SelectedIngredients.Any(ingredient => ingredient.IsIncluded); }
        }

        public bool IsCartEmpty
        {
            get { return CartItems.Count == 0 && (CurrentOrder == null || CurrentOrder.Coupon == null); }
        }

        public int CartCount
        {
            get { return CurrentOrder == null ? 0 : CurrentOrder.ItemCount; }
        }

        public decimal CartOriginalTotal
        {
            get { return CurrentOrder == null ? 0m : CurrentOrder.TotalAmount; }
        }

        public decimal CartAutomaticDiscount
        {
            get { return CurrentOrder == null ? 0m : CurrentOrder.AutomaticDiscountAmount; }
        }

        public decimal CartTotal
        {
            get { return CurrentOrder == null ? 0m : CurrentOrder.PayableTotal; }
        }

        public bool HasCartDiscount
        {
            get { return CurrentOrder != null && CurrentOrder.HasDiscount; }
        }

        private string statusMessage = "";
        public ObservableCollection<DishDto> Dishes { get; } = new ObservableCollection<DishDto>();

        public DishDto SelectedDish
        {
            get { return selectedDish; }
            set
            {
                SetSelectedDish(value, false, null);
            }
        }

        public string StatusMessage
        {
            get { return statusMessage; }
            private set
            {
                statusMessage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasNoResults));
            }
        }

        private string checkoutMessage;
        public string CheckoutMessage
        {
            get { return checkoutMessage; }
            private set
            {
                checkoutMessage = value;
                OnPropertyChanged();
            }
        }

        public ApplicationViewModel(IStoreModel storeModel, OrderDto currentOrder, IDialogService dialogService, DemoPaymentOptions demoPaymentOptions,
            bool isAdministrator = false, bool hasBonusAccount = false)
        {
            if (storeModel == null)
            {
                throw new ArgumentNullException(nameof(storeModel));
            }
            if (currentOrder == null)
            {
                throw new ArgumentNullException(nameof(currentOrder));
            }
            if (dialogService == null)
            {
                throw new ArgumentNullException(nameof(dialogService));
            }
            if (demoPaymentOptions == null)
            {
                throw new ArgumentNullException(nameof(demoPaymentOptions));
            }

            this.storeModel = storeModel;
            this.dialogService = dialogService;
            this.demoPaymentOptions = demoPaymentOptions;
            CurrentOrder = currentOrder;
            IsAdministrator = isAdministrator;
            HasBonusAccount = hasBonusAccount;
            Statistics = new StatisticsViewModel(storeModel, currentOrder.CustomerLogin);
            RefreshCart(currentOrder);

            MenuItems = CollectionViewSource.GetDefaultView(Dishes);
            MenuItems.Filter = MatchesSearch;

            OpenCheckoutCommand = new RelayCommand(parameter => OpenCheckout(), parameter => !IsCartEmpty);
            AddCouponCommand = new RelayCommand(AddCoupon, parameter => parameter is CouponDto);
            RemoveCouponCommand = new RelayCommand(parameter => RemoveCoupon());
            NavigateCommand = new RelayCommand(Navigate);
            RefreshOrdersCommand = new RelayCommand(parameter => LoadOrders(), parameter => IsAdministrator);
            AdvanceOrderCommand = new RelayCommand(AdvanceOrder,
                parameter => IsAdministrator && parameter is OrderSummaryDto order && order.CanAdvance);
            CloseDishCommand = new RelayCommand(parameter => SetSelectedDish(null, false, null));
            AddToCartCommand = new RelayCommand(AddSelectedDish, parameter => CanAddSelectedDish());
            OpenCartItemCommand = new RelayCommand(OpenCartItem, parameter => parameter is OrderItemDto);
            RemoveFromCartCommand = new RelayCommand(RemoveCartItem);
            IncreaseQuantityCommand = new RelayCommand(
                parameter => ChangeQuantity(parameter, 1),
                parameter => CanChangeQuantity(parameter, 1));
            DecreaseQuantityCommand = new RelayCommand(
                parameter => ChangeQuantity(parameter, -1),
                parameter => CanChangeQuantity(parameter, -1));
        }

        private void RefreshCart(OrderDto order)
        {
            CurrentOrder = order;
            CartItems.Clear();
            foreach (OrderItemDto item in order.Items)
            {
                CartItems.Add(item);
            }
            NotifyCartChanged();
            CommandManager.InvalidateRequerySuggested();
        }

        private void NotifyCartChanged()
        {
            OnPropertyChanged(nameof(IsCartEmpty));
            OnPropertyChanged(nameof(CartCount));
            OnPropertyChanged(nameof(CartOriginalTotal));
            OnPropertyChanged(nameof(CartAutomaticDiscount));
            OnPropertyChanged(nameof(CartTotal));
            OnPropertyChanged(nameof(HasCartDiscount));
        }

        private void SetSelectedDish(DishDto dish, bool fromCart, ICollection<string> excludedIngredients)
        {
            selectedDish = dish;
            isCartDishPreview = dish != null && fromCart;
            LoadSelectedIngredients(dish, excludedIngredients);
            OnPropertyChanged(nameof(SelectedDish));
            OnPropertyChanged(nameof(HasDishDetails));
            OnPropertyChanged(nameof(IsCartDishPreview));
            OnPropertyChanged(nameof(CanAddSelectedDishToCart));
            OnPropertyChanged(nameof(CanEditSelectedIngredients));
            OnPropertyChanged(nameof(ShowIngredientError));
            CommandManager.InvalidateRequerySuggested();
        }

        private void LoadSelectedIngredients(DishDto dish, ICollection<string> excludedIngredients)
        {
            foreach (IngredientOptionViewModel option in SelectedIngredients)
            {
                option.PropertyChanged -= OnSelectedIngredientChanged;
            }
            SelectedIngredients.Clear();

            if (dish != null && dish.Ingredients != null)
            {
                foreach (DishIngredientDto ingredient in dish.Ingredients)
                {
                    var option = new IngredientOptionViewModel(ingredient);
                    option.IsIncluded = excludedIngredients == null || !excludedIngredients.Contains(option.Name);
                    option.PropertyChanged += OnSelectedIngredientChanged;
                    SelectedIngredients.Add(option);
                }
            }
            OnPropertyChanged(nameof(HasSelectedIngredients));
            OnPropertyChanged(nameof(ShowIngredientError));
        }

        private void OnSelectedIngredientChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(IngredientOptionViewModel.IsIncluded))
            {
                OnPropertyChanged(nameof(HasSelectedIngredients));
                OnPropertyChanged(nameof(ShowIngredientError));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private void OpenCheckout()
        {
            CheckoutMessage = "";
            PaymentViewModel payment;
            try
            {
                CheckoutQuoteDto quote = storeModel.BeginCheckout();
                RefreshCart(storeModel.GetCurrentOrder());
                payment = new PaymentViewModel(storeModel, quote, dialogService, demoPaymentOptions);
            }
            catch (CheckoutException ex)
            {
                if (CurrentOrder.Status == OrderStatusDto.Unpaid)
                {
                    RefreshCart(storeModel.ReturnToCart());
                }
                CheckoutMessage = UserMessageMapper.FromCheckoutError(ex.ErrorCode);
                return;
            }
            catch (Exception)
            {
                if (CurrentOrder.Status == OrderStatusDto.Unpaid)
                {
                    RefreshCart(storeModel.ReturnToCart());
                }
                CheckoutMessage = "Не удалось рассчитать заказ. Проверьте подключение к базе.";
                return;
            }

            dialogService.ShowPayment(payment);
            if (!payment.IsPaid && !payment.IsCancelled)
            {
                RefreshCart(storeModel.ReturnToCart());
                return;
            }

            string login = CurrentOrder.CustomerLogin;
            RefreshCart(storeModel.CreateOrder(login));
            CheckoutMessage = payment.IsPaid ? payment.Receipt : "Заказ отменён.";
            if (payment.IsPaid && HasBonusAccount)
            {
                try
                {
                    BonusBalance = storeModel.GetBonusBalance(login);
                    RefreshActiveDiscounts();
                }
                catch (Exception)
                {
                    StatusMessage = "Не удалось обновить баланс бонусов.";
                }
            }
        }

        private void Navigate(object parameter)
        {
            string section = parameter as string;
            if (section == "Меню" || section == "Корзина" ||
                (IsAdministrator && (section == "Статистика" || section == "Заказы" || section == "Создать купон")))
            {
                CurrentSection = section;
                if (section == "Заказы")
                {
                    LoadOrders();
                }
                else if (section == "Меню")
                {
                    ReloadAvailableCoupons();
                    RefreshActiveDiscounts();
                }
                else if (section == "Создать купон" && CouponCreation != null)
                {
                    CouponCreation.RefreshCoupons();
                }
                else if (section == "Статистика")
                {
                    Statistics.Build();
                }
            }
        }

        private void LoadOrders()
        {
            StatusMessage = "";
            try
            {
                Orders = storeModel.GetOrders(CurrentOrder.CustomerLogin);
                OnPropertyChanged(nameof(Orders));
            }
            catch (Exception)
            {
                StatusMessage = "Не удалось загрузить заказы.";
            }
        }

        private void AdvanceOrder(object parameter)
        {
            if (!IsAdministrator || !(parameter is OrderSummaryDto order))
            {
                return;
            }

            try
            {
                storeModel.AdvanceOrder(CurrentOrder.CustomerLogin, order.Id, order.Status);
                LoadOrders();
            }
            catch (CheckoutException ex)
            {
                LoadOrders();
                StatusMessage = UserMessageMapper.FromCheckoutError(ex.ErrorCode);
            }
            catch (Exception)
            {
                StatusMessage = "Не удалось обновить статус заказа.";
            }
        }

        private void AddSelectedDish(object parameter)
        {
            DishDto dish = SelectedDish;
            if (dish == null || (SelectedIngredients.Count > 0 && !HasSelectedIngredients))
            {
                return;
            }

            List<OrderIngredientDto> included = SelectedIngredients
                .Where(ingredient => ingredient.IsIncluded)
                .Select(ingredient => new OrderIngredientDto
                {
                    Name = ingredient.Name,
                    Quantity = ingredient.Quantity
                })
                .ToList();

            if (storeModel.CanAddDish(dish, included))
            {
                RefreshCart(storeModel.AddDish(dish, included));
                SelectedDish = null;
            }
        }

        private void OpenCartItem(object parameter)
        {
            OrderItemDto item = parameter as OrderItemDto;
            if (item == null)
            {
                return;
            }
            DishDto dish = Dishes.FirstOrDefault(candidate => candidate.Id == item.DishId);
            if (dish != null)
            {
                SetSelectedDish(dish, true, item.ExcludedIngredients);
            }
        }

        private bool CanAddSelectedDish()
        {
            return SelectedDish != null && !isCartDishPreview && (SelectedIngredients.Count == 0 || HasSelectedIngredients);
        }

        private void RemoveCartItem(object parameter)
        {
            OrderItemDto item = parameter as OrderItemDto;
            if (item != null)
            {
                RefreshCart(storeModel.RemoveItem(item.LineId));
            }
        }

        private bool CanChangeQuantity(object parameter, int change)
        {
            OrderItemDto item = parameter as OrderItemDto;
            return item != null && storeModel.CanChangeQuantity(item.LineId, item.Quantity + change);
        }

        private void ChangeQuantity(object parameter, int change)
        {
            OrderItemDto item = parameter as OrderItemDto;
            if (item != null)
            {
                RefreshCart(storeModel.ChangeQuantity(item.LineId, item.Quantity + change));
            }
        }

        private void AddCoupon(object parameter)
        {
            CouponDto coupon = parameter as CouponDto;
            if (coupon == null)
            {
                return;
            }
            StatusMessage = "";
            try
            {
                RefreshCart(storeModel.AddCoupon(coupon.Id));
            }
            catch (CheckoutException ex)
            {
                StatusMessage = UserMessageMapper.FromCheckoutError(ex.ErrorCode);
            }
            catch (Exception)
            {
                StatusMessage = "Не удалось применить купон.";
            }
        }

        private void RemoveCoupon()
        {
            StatusMessage = "";
            try
            {
                RefreshCart(storeModel.RemoveCoupon());
            }
            catch (CheckoutException ex)
            {
                StatusMessage = UserMessageMapper.FromCheckoutError(ex.ErrorCode);
            }
            catch (Exception)
            {
                StatusMessage = "Не удалось убрать купон.";
            }
        }

        private void ReloadAvailableCoupons()
        {
            try
            {
                IReadOnlyList<CouponDto> coupons = storeModel.GetAvailableCoupons();
                AvailableCoupons.Clear();
                foreach (CouponDto coupon in coupons)
                {
                    AvailableCoupons.Add(coupon);
                }
            }
            catch (Exception)
            {
                AvailableCoupons.Clear();
            }
        }

        public void LoadDishes()
        {
            StatusMessage = "";
            try
            {
                List<DishDto> dishes = storeModel.LoadDishes(CurrentOrder.CustomerLogin);
                SelectedDish = null;
                Dishes.Clear();
                foreach (DishDto dish in dishes)
                {
                    Dishes.Add(dish);
                }
                if (IsAdministrator)
                {
                    if (CouponCreation == null)
                    {
                        CouponCreation = new CouponCreationViewModel(storeModel, CurrentOrder.CustomerLogin, Dishes, dialogService);
                        OnPropertyChanged(nameof(CouponCreation));
                    }
                    else
                    {
                        CouponCreation.RefreshCoupons();
                    }
                }
                ReloadAvailableCoupons();
                if (HasBonusAccount)
                {
                    BonusBalance = storeModel.GetBonusBalance(CurrentOrder.CustomerLogin);
                }
                OnPropertyChanged(nameof(HasNoResults));
            }
            catch (Exception)
            {
                StatusMessage = "Не удалось подключиться к базе данных. Попробуйте открыть приложение позже.";
            }
        }

        private void RefreshActiveDiscounts()
        {
            if (!HasBonusAccount)
            {
                return;
            }
            try
            {
                List<DishDto> dishes = storeModel.LoadDishes(CurrentOrder.CustomerLogin);
                SelectedDish = null;
                Dishes.Clear();
                foreach (DishDto dish in dishes)
                {
                    Dishes.Add(dish);
                }
            }
            catch (Exception)
            {
                // Скидка не критична для отображения меню; при оплате она пересчитается заново.
            }
        }

        private bool MatchesSearch(object item)
        {
            DishDto dish = (DishDto)item;
            string query = SearchText.Trim();
            return Matches(dish.Name, query) || Matches(dish.Category, query) || Matches(dish.Description, query);
        }

        private static bool Matches(string text, string query)
        {
            return (text ?? "").IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string property = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        }
    }
}
