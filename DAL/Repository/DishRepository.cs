using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using CafeSelfService.DomainModel;
using CafeSelfService.Interfaces.Repository;

namespace CafeSelfService.DAL.Repository
{
    // Репозиторий таблицы tabledish.
    public class DishRepository : IRepository<tabledish>
    {
        private readonly CafeDbContext db;

        public DishRepository(CafeDbContext context)
        {
            db = context;
        }

        public List<tabledish> GetList()
        {
            return db.Dishes.AsNoTracking().OrderBy(d => d.name).ToList();
        }

        public tabledish GetItem(int id)
        {
            return db.Dishes.AsNoTracking().FirstOrDefault(d => d.id == id);
        }

        public void Create(tabledish item)
        {
            db.Dishes.Add(item);
        }

        public void Update(tabledish item)
        {
            db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(int id)
        {
            tabledish item = db.Dishes.Find(id);
            if (item != null)
            {
                db.Dishes.Remove(item);
            }
        }
    }
}
