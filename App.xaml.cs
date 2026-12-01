using System.Windows;
using CafeSelfService.BLL.Util;
using CafeSelfService.Util;
using CafeSelfService.ViewModels;
using Ninject;

namespace CafeSelfService
{
    public partial class App : System.Windows.Application
    {
        private IKernel kernel;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Создаём контейнер зависимостей и получаем ViewModel главного окна.
            kernel = new StandardKernel(new NinjectRegistrations(), new ReposModule("CafeDb"), new ExternalServicesModule());

            ShellViewModel shell = kernel.Get<ShellViewModel>();
            MainWindow = new MainWindow { DataContext = shell };
            MainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            kernel?.Dispose();
            base.OnExit(e);
        }
    }
}
