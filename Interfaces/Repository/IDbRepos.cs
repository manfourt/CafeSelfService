using System;
using CafeSelfService.DomainModel;

namespace CafeSelfService.Interfaces.Repository
{
    // UnitOfWork: репозитории работают через общее подключение к БД.
    public interface IDbRepos : IDisposable
    {
        IRepository<tabledish> Dishes { get; }
        IOrderRepository Orders { get; }
        ICouponRepository Coupons { get; }
        IRepository<tableorderitem> OrderItems { get; }
        IRepository<tablepayment> Payments { get; }
        IAccountRepository Accounts { get; }

        int Save();
        void BeginTransaction();
        void Commit();
        void Rollback();
    }
}
