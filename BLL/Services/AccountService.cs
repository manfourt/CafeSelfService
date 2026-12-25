using System;
using System.Text.RegularExpressions;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Repository;
using CafeSelfService.Interfaces.Services;

namespace CafeSelfService.BLL.Services
{
    public class AccountService : IAccountService
    {
        private readonly IDbRepos db;

        // Получаем UnitOfWork из Ninject.
        public AccountService(IDbRepos repos)
        {
            db = repos;
        }

#if DEBUG
        public AuthResultDto SignInForTesting()
        {
            try
            {
                string testLogin = AccessRules.PrivilegedClientLogin;
                short? role = db.Accounts.GetTestAccountRole(testLogin);
                if (role != 0)
                {
                    return new AuthResultDto { Error = AuthErrorCode.TestAccountNotFound };
                }
                return new AuthResultDto
                {
                    Login = testLogin,
                    Role = role,
                    HasManagementAccess = AccessRules.CanManage(role, testLogin),
                    Error = AuthErrorCode.None
                };
            }
            catch (Exception)
            {
                return new AuthResultDto { Error = AuthErrorCode.StorageUnavailable };
            }
        }
#endif

        public AuthResultDto Submit(string login, string name, string password, bool registrationMode)
        {
            if (!Regex.IsMatch(login ?? "", @"\A[A-Za-z0-9_]{3,50}\z") || string.IsNullOrEmpty(password))
            {
                return new AuthResultDto { Error = AuthErrorCode.InvalidLoginOrPasswordFormat };
            }
            if (registrationMode && (!Regex.IsMatch(name ?? "", @"\A[А-ЯЁA-Z]") || password.Length < 15))
            {
                return new AuthResultDto { Error = AuthErrorCode.InvalidRegistrationData };
            }

            short? role;
            try
            {
                if (registrationMode)
                {
                    if (!db.Accounts.Register(login, name, password))
                    {
                        return new AuthResultDto { Error = AuthErrorCode.LoginTaken };
                    }
                    role = 0;
                }
                else
                {
                    role = db.Accounts.SignIn(login, password);
                }
            }
            catch (Exception)
            {
                return new AuthResultDto { Error = AuthErrorCode.StorageUnavailable };
            }

            if (role != 0 && role != 1)
            {
                return new AuthResultDto { Error = AuthErrorCode.InvalidCredentials };
            }

            return new AuthResultDto
            {
                Login = login,
                Role = role,
                HasManagementAccess = AccessRules.CanManage(role, login),
                Error = AuthErrorCode.None
            };
        }

        public decimal GetBonusBalance(string login)
        {
            return db.Accounts.GetBonusBalance(login) ?? 0m;
        }
    }
}
