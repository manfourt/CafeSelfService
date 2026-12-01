using System.Windows;
using System.Windows.Controls;

namespace CafeSelfService
{
    public partial class AuthView : UserControl
    {
        public AuthView()
        {
            InitializeComponent();
            Loaded += (sender, e) => LoginInput.Focus();
#if DEBUG
            TestSignInButton.Visibility = Visibility.Visible;
#endif
        }

        public void FocusLogin()
        {
            LoginInput.Focus();
        }
    }
}
