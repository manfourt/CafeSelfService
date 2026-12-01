using System.Windows;
using CafeSelfService.ViewModels;

namespace CafeSelfService.Services
{
    public class DialogService : IDialogService
    {
        public bool Confirm(string message, string title)
        {
            Window owner = Application.Current == null ? null : Application.Current.MainWindow;
            MessageBoxResult result = owner == null
                ? MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question)
                : MessageBox.Show(owner, message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
            return result == MessageBoxResult.Yes;
        }

        public void ShowMessage(string message, string title)
        {
            Window owner = Application.Current == null ? null : Application.Current.MainWindow;
            if (owner == null)
            {
                MessageBox.Show(message, title);
            }
            else
            {
                MessageBox.Show(owner, message, title);
            }
        }

        public void ShowPayment(PaymentViewModel viewModel)
        {
            Window owner = Application.Current == null ? null : Application.Current.MainWindow;
            var window = new PaymentForm(viewModel) { Owner = owner };
            window.ShowDialog();
        }
    }
}
