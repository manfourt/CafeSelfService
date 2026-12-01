using System.ComponentModel;
using System.Windows;
using CafeSelfService.ViewModels;

namespace CafeSelfService
{
    public partial class PaymentForm : Window
    {
        private readonly PaymentViewModel payment;

        public PaymentForm(PaymentViewModel payment)
        {
            this.payment = payment;
            InitializeComponent();
            DataContext = payment;
            payment.Finished += CloseAfterPayment;
        }

        private void CloseAfterPayment()
        {
            DialogResult = payment.IsPaid;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            if (payment.IsWaiting)
            {
                e.Cancel = true;
            }
        }

        protected override void OnClosed(System.EventArgs e)
        {
            payment.Finished -= CloseAfterPayment;
            base.OnClosed(e);
        }
    }
}
