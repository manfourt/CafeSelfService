namespace CafeSelfService.Interfaces.Repository
{
    public interface IAccountRepository
    {
        bool Register(string login, string name, string password);
        short? SignIn(string login, string password);
        short? GetRole(string login);
        bool TryDebitBonus(string login, decimal amount);

#if DEBUG
        short? GetTestAccountRole();
#endif
    }
}
