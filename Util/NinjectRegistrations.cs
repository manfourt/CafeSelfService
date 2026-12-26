using CafeSelfService.BLL.Services;
using CafeSelfService.Configuration;
using CafeSelfService.Interfaces.Services;
using CafeSelfService.Models;
using CafeSelfService.Services;
using Ninject.Modules;

namespace CafeSelfService.Util
{
    // Регистрация сервисов приложения в Ninject.
    public class NinjectRegistrations : NinjectModule
    {
        public override void Load()
        {
            Bind<IDishService>().To<DishService>();
            Bind<IAccountService>().To<AccountService>();
            Bind<ICheckoutService>().To<CheckoutService>();
            Bind<ICouponService>().To<CouponService>();
            Bind<IPricingService>().To<PricingService>();
            Bind<IOrderController>().To<OrderController>();
            Bind<IStatisticsService>().To<StatisticsService>();
            Bind<IStatisticsPdfExporter>().To<StatisticsPdfExporter>();
            Bind<IAuthModel>().To<AuthModel>();
            Bind<IStoreModel>().To<StoreModel>();
            Bind<IDialogService>().To<DialogService>();
            Bind<INavigationService>().To<NavigationService>().InSingletonScope();
            Bind<DemoPaymentOptions>().ToSelf().InSingletonScope();
        }
    }
}
