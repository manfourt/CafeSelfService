using System;

namespace CafeSelfService.BLL.Services
{
    // Администратор имеет полный доступ по роли, а клиент Alex — по логину.
    public static class AccessRules
    {
        public const string PrivilegedClientLogin = "Alex";

        public static bool CanManage(short? role, string login)
        {
            return role == 1
                || (role == 0 && string.Equals(login, PrivilegedClientLogin, StringComparison.Ordinal));
        }
    }
}
