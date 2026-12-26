using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using CafeSelfService.DTO;
using CafeSelfService.ViewModels;

namespace CafeSelfService
{
    public partial class CartForm : UserControl
    {
        public CartForm()
        {
            InitializeComponent();
        }

        private void CartItemRow_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            // Кнопки изменения количества и удаления не должны открывать карточку.
            if (IsInsideButton(e.OriginalSource as DependencyObject))
            {
                return;
            }

            var row = sender as FrameworkElement;
            var item = row == null ? null : row.DataContext as OrderItemDto;
            var viewModel = DataContext as ApplicationViewModel;
            if (item != null && viewModel != null && viewModel.OpenCartItemCommand.CanExecute(item))
            {
                viewModel.OpenCartItemCommand.Execute(item);
                e.Handled = true;
            }
        }

        private static bool IsInsideButton(DependencyObject source)
        {
            while (source != null)
            {
                if (source is Button)
                {
                    return true;
                }
                source = source is Visual || source is Visual3D
                    ? VisualTreeHelper.GetParent(source)
                    : LogicalTreeHelper.GetParent(source);
            }
            return false;
        }
    }
}
