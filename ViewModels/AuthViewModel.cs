using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CafeSelfService.DTO;
using CafeSelfService.Models;
using CafeSelfService.Services;

namespace CafeSelfService.ViewModels
{
    public class AuthViewModel : INotifyPropertyChanged
    {
        private readonly IAuthModel model;
        private readonly INavigationService navigation;
        private string login = "";
        private string name = "";
        private string password = "";
        private string error = "";
        private bool isRegistrationMode;

        public AuthViewModel(IAuthModel model, INavigationService navigation)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            if (navigation == null)
            {
                throw new ArgumentNullException(nameof(navigation));
            }
            this.model = model;
            this.navigation = navigation;

            SubmitCommand = new RelayCommand(parameter => Submit());
            SwitchModeCommand = new RelayCommand(parameter => ToggleMode());
            SignInForTestingCommand = new RelayCommand(parameter => SignInForTesting());
        }

        public RelayCommand SubmitCommand { get; }
        public RelayCommand SwitchModeCommand { get; }
        public RelayCommand SignInForTestingCommand { get; }

        public string Login
        {
            get { return login; }
            set
            {
                login = value ?? "";
                OnPropertyChanged();
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                name = value ?? "";
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get { return password; }
            set
            {
                password = value ?? "";
                OnPropertyChanged();
            }
        }

        public bool IsRegistrationMode
        {
            get { return isRegistrationMode; }
            private set
            {
                if (isRegistrationMode == value)
                {
                    return;
                }
                isRegistrationMode = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(AuthTitle));
                OnPropertyChanged(nameof(SubmitButtonText));
                OnPropertyChanged(nameof(SwitchButtonText));
            }
        }

        public string AuthTitle
        {
            get { return IsRegistrationMode ? "Регистрация" : "Вход"; }
        }

        public string SubmitButtonText
        {
            get { return IsRegistrationMode ? "Зарегистрироваться" : "Войти"; }
        }

        public string SwitchButtonText
        {
            get { return IsRegistrationMode ? "Уже есть аккаунт" : "Создать аккаунт"; }
        }

        public string Error
        {
            get { return error; }
            private set
            {
                error = value ?? "";
                OnPropertyChanged();
            }
        }

        public void ToggleMode()
        {
            IsRegistrationMode = !IsRegistrationMode;
            Error = "";
            Password = "";
        }

        private void Submit()
        {
            Error = "";
            string loginValue = Login.Trim();
            AuthResultDto result = model.Submit(loginValue, Name.Trim(), Password ?? "", IsRegistrationMode);
            Password = "";
            Error = UserMessageMapper.FromAuthError(result.Error);
            if (!result.Role.HasValue)
            {
                return;
            }

            navigation.ShowMain(result.Login ?? loginValue, result.HasManagementAccess, result.Role == 0);
        }

        private void SignInForTesting()
        {
            Error = "";
            Password = "";
#if DEBUG
            AuthResultDto result = model.SignInForTesting();
            Error = UserMessageMapper.FromAuthError(result.Error);
            if (!result.Role.HasValue || string.IsNullOrEmpty(result.Login))
            {
                return;
            }

            navigation.ShowMain(result.Login, result.HasManagementAccess, result.Role == 0);
#endif
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string property = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        }
    }
}
