using System;

namespace CafeSelfService.Services
{
    // Переключение экранов приложения.
    public interface INavigationService
    {
        object CurrentViewModel { get; }
        event Action<object> CurrentViewModelChanged;
        void Start();
        void ShowMain(string login, bool hasManagementAccess, bool hasBonusAccount);
    }
}
