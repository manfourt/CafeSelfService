using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Threading;
using CafeSelfService.Configuration;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Errors;
using CafeSelfService.Models;
using CafeSelfService.Services;

namespace CafeSelfService.ViewModels
{
    public class PaymentViewModel : INotifyPropertyChanged
    {
        private readonly IStoreModel storeModel;
        private readonly IDialogService dialogService;
        private string cardNumber = "";
        private string expiry = "";
        private string securityCode = "";
        private bool useBonus;
        private bool needReceipt = true;
        private int paymentMethod;
        private string error;
        private string receipt;
        private int paidOrderId;
        private bool isWaiting;
        private bool isPaid;
        private bool isCancelled;
        private readonly DispatcherTimer waitingTimer;
        private PaymentType pendingType;
        private bool pendingUseBonus;
        private CardDetailsDto pendingCard;

        public PaymentViewModel(IStoreModel storeModel, CheckoutQuoteDto quote, IDialogService dialogService, DemoPaymentOptions demoOptions)
        {
            if (storeModel == null)
            {
                throw new ArgumentNullException(nameof(storeModel));
            }
            if (quote == null)
            {
                throw new ArgumentNullException(nameof(quote));
            }
            if (dialogService == null)
            {
                throw new ArgumentNullException(nameof(dialogService));
            }
            if (demoOptions == null)
            {
                throw new ArgumentNullException(nameof(demoOptions));
            }

            this.storeModel = storeModel;
            this.dialogService = dialogService;
            Quote = quote;

            // Значения карты по умолчанию для учебного режима оплаты.
            cardNumber = demoOptions.DefaultCardNumber ?? "";
            expiry = demoOptions.DefaultExpiry ?? "";
            securityCode = demoOptions.DefaultSecurityCode ?? "";

            ConfirmCommand = new RelayCommand(Confirm, parameter => !IsPaid && !IsWaiting && !IsCancelled);
            CancelCommand = new RelayCommand(CancelOrder, parameter => !IsPaid && !IsWaiting && !IsCancelled);

            waitingTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
            waitingTimer.Tick += OnWaitingFinished;
        }

        public CheckoutQuoteDto Quote { get; }

        public string CardNumber
        {
            get { return cardNumber; }
            set
            {
                cardNumber = value ?? "";
                OnPropertyChanged();
            }
        }

        public string Expiry
        {
            get { return expiry; }
            set
            {
                expiry = value ?? "";
                OnPropertyChanged();
            }
        }

        public string SecurityCode
        {
            get { return securityCode; }
            set
            {
                securityCode = value ?? "";
                OnPropertyChanged();
            }
        }

        public bool UseBonus
        {
            get { return useBonus; }
            set
            {
                useBonus = value;
                OnPropertyChanged();
            }
        }

        public bool NeedReceipt
        {
            get { return needReceipt; }
            set
            {
                needReceipt = value;
                OnPropertyChanged();
            }
        }

        public int PaymentMethod
        {
            get { return paymentMethod; }
            set
            {
                if (paymentMethod == value)
                {
                    return;
                }
                paymentMethod = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ShowCardFields));
                OnPropertyChanged(nameof(ShowPartialBonus));
            }
        }

        public bool ShowCardFields
        {
            get { return PaymentMethod == 0; }
        }

        public bool ShowPartialBonus
        {
            get { return PaymentMethod != 2; }
        }

        public string Error
        {
            get { return error; }
            private set
            {
                error = value;
                OnPropertyChanged();
            }
        }

        public string Receipt
        {
            get { return receipt; }
            private set
            {
                receipt = value;
                OnPropertyChanged();
            }
        }

        public int PaidOrderId
        {
            get { return paidOrderId; }
            private set
            {
                paidOrderId = value;
                OnPropertyChanged();
            }
        }

        public bool IsWaiting
        {
            get { return isWaiting; }
            private set
            {
                isWaiting = value;
                OnPropertyChanged();
            }
        }

        public bool IsPaid
        {
            get { return isPaid; }
            private set
            {
                isPaid = value;
                OnPropertyChanged();
            }
        }

        public bool IsCancelled
        {
            get { return isCancelled; }
            private set
            {
                isCancelled = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand ConfirmCommand { get; }
        public RelayCommand CancelCommand { get; }

        public event Action Finished;
        public event PropertyChangedEventHandler PropertyChanged;

        private void Confirm(object parameter)
        {
            if (IsPaid || IsWaiting || IsCancelled)
            {
                return;
            }

            PaymentType type = PaymentMethod == 1 ? PaymentType.Cash :
                PaymentMethod == 2 ? PaymentType.Bonus : PaymentType.Card;
            CardDetailsDto card = type == PaymentType.Card
                ? new CardDetailsDto(CardNumber, Expiry, SecurityCode)
                : null;

            if (type == PaymentType.Cash && (!UseBonus || Quote.AvailableBonus < Quote.Total) && Quote.Total > 0)
            {
                pendingType = type;
                pendingUseBonus = UseBonus;
                pendingCard = card;
                IsWaiting = true;
                CommandManager.InvalidateRequerySuggested();
                waitingTimer.Start();
                return;
            }

            CompletePayment(type, UseBonus, card);
        }

        private void OnWaitingFinished(object sender, EventArgs e)
        {
            waitingTimer.Stop();
            IsWaiting = false;
            CompletePayment(pendingType, pendingUseBonus, pendingCard);
        }

        private void CompletePayment(PaymentType type, bool useBonus, CardDetailsDto card)
        {
            try
            {
                PaymentResultDto result = storeModel.ConfirmPayment(Quote, type, useBonus, card, NeedReceipt);
                IsPaid = true;
                PaidOrderId = result.OrderId;
                Receipt = string.Format("Заказ №{0} оплачен. Итого: {1:0.00} ₽.", result.OrderId, Quote.Total);
                if (result.BonusBalanceAfter.HasValue)
                {
                    Receipt += string.Format("\nНачислено бонусов: {0:0.00}.", result.AccruedBonus);
                }
                if (NeedReceipt && result.Receipt != null && result.Receipt.Success)
                {
                    Receipt += "\nPDF-чек сохранён.";
                }
                else if (NeedReceipt)
                {
                    Receipt += "\nНе удалось сохранить PDF-чек.";
                }
            }
            catch (CheckoutException ex)
            {
                DisplayFailure(UserMessageMapper.FromCheckoutError(ex.ErrorCode));
                CommandManager.InvalidateRequerySuggested();
                return;
            }
            catch (Exception)
            {
                DisplayFailure("Не удалось сохранить заказ. Корзина сохранена.");
                CommandManager.InvalidateRequerySuggested();
                return;
            }

            CommandManager.InvalidateRequerySuggested();
            Finished?.Invoke();
        }

        private void CancelOrder(object parameter)
        {
            if (IsPaid || IsWaiting || IsCancelled)
            {
                return;
            }
            if (!dialogService.Confirm("Отменить заказ и очистить корзину?", "Отмена заказа"))
            {
                return;
            }

            storeModel.CancelOrder();
            IsCancelled = true;
            CommandManager.InvalidateRequerySuggested();
            Finished?.Invoke();
        }

        private void DisplayFailure(string message)
        {
            Error = message;
        }

        private void OnPropertyChanged([CallerMemberName] string property = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        }
    }
}
