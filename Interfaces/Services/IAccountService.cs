using CafeSelfService.DTO;

namespace CafeSelfService.Interfaces.Services
{
    public interface IAccountService
    {
        AuthResultDto Submit(string login, string name, string password, bool registrationMode);

#if DEBUG
        AuthResultDto SignInForTesting();
#endif
    }
}
