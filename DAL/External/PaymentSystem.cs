using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Services;

namespace CafeSelfService.DAL.External
{
    // Простая имитация платёжной системы для учебного проекта.
    public class PaymentSystem : ICardPaymentGateway
    {
        public bool SendRequisites(decimal amount, CardDetailsDto card)
        {
            // Принимаем только заранее заданные тестовые реквизиты.
            return amount > 0 && card != null
                && card.Number?.Replace(" ", "") == "4242424242424242"
                && card.Expiry == "12/30" && card.SecurityCode == "123";
        }
    }
}
