namespace CafeSelfService.Configuration
{
    // Тестовые реквизиты карты для учебной имитации оплаты.
    public class DemoPaymentOptions
    {
        public string DefaultCardNumber { get; set; } = "4242 4242 4242 4242";
        public string DefaultExpiry { get; set; } = "12/30";
        public string DefaultSecurityCode { get; set; } = "123";
    }
}
