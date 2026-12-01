using CafeSelfService.DTO;

namespace CafeSelfService.Models
{
    // Модель для работы с входом и регистрацией.
    public interface IAuthModel
    {
        AuthResultDto Submit(string login, string name, string password, bool registrationMode);

#if DEBUG
        AuthResultDto SignInForTesting();
#endif
    }
}
