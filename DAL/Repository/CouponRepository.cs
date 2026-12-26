using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using CafeSelfService.DomainModel;
using CafeSelfService.Interfaces.Repository;
using Npgsql;

namespace CafeSelfService.DAL.Repository
{
    // Репозиторий таблиц tablecoupon и tablecoupondish.
    public class CouponRepository : ICouponRepository
    {
        private readonly CafeDbContext db;

        public CouponRepository(CafeDbContext context)
        {
            db = context;
        }

        public List<tablecoupon> GetCoupons()
        {
            return db.Coupons.AsNoTracking().OrderBy(c => c.id).ToList();
        }

        public List<int> GetCouponDishIds(int couponId)
        {
            return db.CouponDishes.AsNoTracking()
                .Where(item => item.id_coupon == couponId)
                .OrderBy(item => item.id_dish)
                .Select(item => item.id_dish)
                .ToList();
        }

        public int CreateCoupon(tablecoupon coupon, IEnumerable<int> dishIds)
        {
            db.Coupons.Add(coupon);
            db.SaveChanges();

            foreach (int dishId in dishIds)
            {
                db.CouponDishes.Add(new tablecoupondish { id_coupon = coupon.id, id_dish = dishId });
            }
            db.SaveChanges();
            return coupon.id;
        }

        public bool DeleteCoupon(int couponId)
        {
            // Состав купона удаляется каскадно, а у исторических заказов id_coupon становится NULL.
            return db.Database.ExecuteSqlCommand(
                "DELETE FROM public.tablecoupon WHERE id = @id",
                new NpgsqlParameter("id", couponId)) == 1;
        }
    }
}
