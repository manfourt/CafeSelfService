using System;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Services;

namespace CafeSelfService.Models
{
    public class AuthModel : IAuthModel
    {
        private readonly IAccountService accounts;

        public AuthModel(IAccountService accounts)
        {
            if (accounts == null)
            {
                throw new ArgumentNullException(nameof(accounts));
            }
            this.accounts = accounts;
        }

        public AuthResultDto Submit(string login, string name, string password, bool registrationMode)
        {
            return accounts.Submit(login, name, password, registrationMode);
        }

#if DEBUG
        public AuthResultDto SignInForTesting()
        {
            return accounts.SignInForTesting();
        }
#endif
    }
}
