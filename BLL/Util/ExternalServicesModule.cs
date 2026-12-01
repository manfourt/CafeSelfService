using CafeSelfService.DAL.External;
using CafeSelfService.Interfaces.Services;
using Ninject.Modules;

namespace CafeSelfService.BLL.Util
{
    // Подключаем реализации оплаты и печати чеков.
    public class ExternalServicesModule : NinjectModule
    {
        public override void Load()
        {
            Bind<ICardPaymentGateway>().To<PaymentSystem>();
            Bind<IReceiptPrinter>().To<ReceiptPdfPrinter>();
        }
    }
}
