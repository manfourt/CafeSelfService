using CafeSelfService.ViewModels;

namespace CafeSelfService.Services
{
    // Диалоговые окна и сообщения.
    public interface IDialogService
    {
        bool Confirm(string message, string title);
        void ShowMessage(string message, string title);
        void ShowPayment(PaymentViewModel viewModel);
    }
}
