using System.Data;
using System.Data.Entity;
using CafeSelfService.DomainModel;
using CafeSelfService.Interfaces.Repository;

namespace CafeSelfService.DAL.Repository
{
    // UnitOfWork: репозитории работают через один экземпляр CafeDbContext.
    public class DbReposPgs : IDbRepos
    {
        private readonly CafeDbContext db;
        private DbContextTransaction transaction;
        private DishRepository dishRepository;
        private CouponRepository couponRepository;
        private OrderRepositoryPgs orderRepository;
        private OrderItemRepository orderItemRepository;
        private PaymentRepositoryPgs paymentRepository;
        private AccountRepository accountRepository;

        public DbReposPgs(string connectionName)
        {
            db = new CafeDbContext(connectionName);
        }

        public IRepository<tabledish> Dishes
        {
            get
            {
                if (dishRepository == null)
                {
                    dishRepository = new DishRepository(db);
                }
                return dishRepository;
            }
        }

        public IOrderRepository Orders
        {
            get
            {
                if (orderRepository == null)
                {
                    orderRepository = new OrderRepositoryPgs(db);
                }
                return orderRepository;
            }
        }

        public ICouponRepository Coupons
        {
            get
            {
                if (couponRepository == null)
                {
                    couponRepository = new CouponRepository(db);
                }
                return couponRepository;
            }
        }

        public IRepository<tableorderitem> OrderItems
        {
            get
            {
                if (orderItemRepository == null)
                {
                    orderItemRepository = new OrderItemRepository(db);
                }
                return orderItemRepository;
            }
        }

        public IRepository<tablepayment> Payments
        {
            get
            {
                if (paymentRepository == null)
                {
                    paymentRepository = new PaymentRepositoryPgs(db);
                }
                return paymentRepository;
            }
        }

        public IAccountRepository Accounts
        {
            get
            {
                if (accountRepository == null)
                {
                    accountRepository = new AccountRepository(db);
                }
                return accountRepository;
            }
        }

        public int Save()
        {
            return db.SaveChanges();
        }

        public void BeginTransaction()
        {
            if (transaction != null)
            {
                transaction.Dispose();
            }
            transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
        }

        public void Commit()
        {
            if (transaction == null)
            {
                return;
            }
            transaction.Commit();
            transaction.Dispose();
            transaction = null;
        }

        public void Rollback()
        {
            if (transaction == null)
            {
                return;
            }
            try
            {
                transaction.Rollback();
            }
            finally
            {
                transaction.Dispose();
                transaction = null;
            }
        }

        public void Dispose()
        {
            if (transaction != null)
            {
                try
                {
                    transaction.Rollback();
                }
                finally
                {
                    transaction.Dispose();
                    transaction = null;
                }
            }
            db.Dispose();
        }
    }
}
