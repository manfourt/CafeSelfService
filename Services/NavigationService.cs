using System;
using CafeSelfService.Configuration;
using CafeSelfService.DTO;
using CafeSelfService.Models;
using CafeSelfService.ViewModels;

namespace CafeSelfService.Services
{
    // Открывает экран входа, а после авторизации — основную ViewModel.
    public class NavigationService : INavigationService
    {
        private readonly IAuthModel authModel;
        private readonly IStoreModel storeModel;
        private readonly IDialogService dialogService;
        private readonly DemoPaymentOptions demoPaymentOptions;

        public NavigationService(IAuthModel authModel, IStoreModel storeModel, IDialogService dialogService, DemoPaymentOptions demoPaymentOptions)
        {
            if (authModel == null)
            {
                throw new ArgumentNullException(nameof(authModel));
            }
            if (storeModel == null)
            {
                throw new ArgumentNullException(nameof(storeModel));
            }
            if (dialogService == null)
            {
                throw new ArgumentNullException(nameof(dialogService));
            }
            if (demoPaymentOptions == null)
            {
                throw new ArgumentNullException(nameof(demoPaymentOptions));
            }
            this.authModel = authModel;
            this.storeModel = storeModel;
            this.dialogService = dialogService;
            this.demoPaymentOptions = demoPaymentOptions;
        }

        public object CurrentViewModel { get; private set; }

        public event Action<object> CurrentViewModelChanged;

        public void Start()
        {
            SetCurrent(new AuthViewModel(authModel, this));
        }

        public void ShowMain(string login, bool hasManagementAccess, bool hasBonusAccount)
        {
            OrderDto order = storeModel.CreateOrder(login);
            var viewModel = new ApplicationViewModel(storeModel, order, dialogService, demoPaymentOptions,
                hasManagementAccess, hasBonusAccount);
            SetCurrent(viewModel);
            viewModel.LoadDishes();
        }

        private void SetCurrent(object viewModel)
        {
            CurrentViewModel = viewModel;
            CurrentViewModelChanged?.Invoke(viewModel);
        }
    }
}
