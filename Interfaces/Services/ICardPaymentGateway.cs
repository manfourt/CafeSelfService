using CafeSelfService.DTO;

namespace CafeSelfService.Interfaces.Services
{
    public interface ICardPaymentGateway
    {
        bool SendRequisites(decimal amount, CardDetailsDto card);
    }
}
