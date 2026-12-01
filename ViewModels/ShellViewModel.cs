using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CafeSelfService.Services;

namespace CafeSelfService.ViewModels
{
    // ViewModel главного окна. Хранит ViewModel текущего экрана.
    public class ShellViewModel : INotifyPropertyChanged
    {
        private readonly INavigationService navigation;
        private object currentViewModel;

        public ShellViewModel(INavigationService navigation)
        {
            if (navigation == null)
            {
                throw new ArgumentNullException(nameof(navigation));
            }
            this.navigation = navigation;
            navigation.CurrentViewModelChanged += OnCurrentViewModelChanged;
            navigation.Start();
        }

        public object CurrentViewModel
        {
            get { return currentViewModel; }
            private set
            {
                if (ReferenceEquals(currentViewModel, value))
                {
                    return;
                }
                currentViewModel = value;
                OnPropertyChanged();
            }
        }

        private void OnCurrentViewModelChanged(object viewModel)
        {
            CurrentViewModel = viewModel;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string property = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        }
    }
}
