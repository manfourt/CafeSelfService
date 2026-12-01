using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using CafeSelfService.DomainModel;
using CafeSelfService.Interfaces.Repository;

namespace CafeSelfService.DAL.Repository
{
    // Репозиторий таблицы tablepayment.
    public class PaymentRepositoryPgs : IRepository<tablepayment>
    {
        private readonly CafeDbContext db;

        public PaymentRepositoryPgs(CafeDbContext context)
        {
            db = context;
        }

        public List<tablepayment> GetList()
        {
            return db.Payments.ToList();
        }

        public tablepayment GetItem(int id)
        {
            return db.Payments.Find(id);
        }

        public void Create(tablepayment item)
        {
            db.Payments.Add(item);
        }

        public void Update(tablepayment item)
        {
            db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(int id)
        {
            tablepayment item = db.Payments.Find(id);
            if (item != null)
            {
                db.Payments.Remove(item);
            }
        }
    }
}
