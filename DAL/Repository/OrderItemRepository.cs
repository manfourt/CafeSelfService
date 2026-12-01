using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using CafeSelfService.DomainModel;
using CafeSelfService.Interfaces.Repository;

namespace CafeSelfService.DAL.Repository
{
    // Репозиторий таблицы tableorderitem.
    public class OrderItemRepository : IRepository<tableorderitem>
    {
        private readonly CafeDbContext db;

        public OrderItemRepository(CafeDbContext context)
        {
            db = context;
        }

        public List<tableorderitem> GetList()
        {
            return db.OrderItems.ToList();
        }

        public tableorderitem GetItem(int id)
        {
            return db.OrderItems.Find(id);
        }

        public void Create(tableorderitem item)
        {
            db.OrderItems.Add(item);
        }

        public void Update(tableorderitem item)
        {
            db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(int id)
        {
            tableorderitem item = db.OrderItems.Find(id);
            if (item != null)
            {
                db.OrderItems.Remove(item);
            }
        }
    }
}
