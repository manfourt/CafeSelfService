using System.Windows.Controls;
using System.Windows.Input;

namespace CafeSelfService
{
    public partial class StoreView : UserControl
    {
        public StoreView()
        {
            InitializeComponent();
        }

        // Прокручиваем всё меню, даже когда курсор находится над карточками или купонами.
        private void MenuScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            var viewer = (ScrollViewer)sender;
            viewer.ScrollToVerticalOffset(viewer.VerticalOffset - e.Delta / 3.0);
            e.Handled = true;
        }

        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {

        }
    }
}
