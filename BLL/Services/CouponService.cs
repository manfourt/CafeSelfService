using System;
using System.Collections.Generic;
using System.Linq;
using CafeSelfService.DomainModel;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Errors;
using CafeSelfService.Interfaces.Repository;
using CafeSelfService.Interfaces.Services;

namespace CafeSelfService.BLL.Services
{
    // Создание и проверка купонов.
    public class CouponService : ICouponService
    {
        private readonly IDbRepos db;
        private readonly IDishService dishes;

        public CouponService(IDbRepos repos, IDishService dishes)
        {
            db = repos;
            this.dishes = dishes;
        }

        public IReadOnlyList<CouponDto> GetAvailableCoupons()
        {
            return LoadCoupons(db.Orders.GetDatabaseTime(), true);
        }

        public IReadOnlyList<CouponDto> GetAllCoupons(string administratorLogin)
        {
            EnsureAdministrator(administratorLogin);
            return LoadCoupons(db.Orders.GetDatabaseTime(), false);
        }

        public int CreateCoupon(string administratorLogin, CreateCouponDto request)
        {
            EnsureAdministrator(administratorLogin);
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            if (request.FixedPrice <= 0)
            {
                throw new CheckoutException(CheckoutErrorCode.CouponInvalidPrice);
            }

            DateTime now = db.Orders.GetDatabaseTime();
            if (request.ValidUntil <= now)
            {
                throw new CheckoutException(CheckoutErrorCode.CouponInvalidValidUntil);
            }

            List<int> dishIds = request.DishIds == null
                ? new List<int>()
                : request.DishIds.Distinct().ToList();
            if (dishIds.Count == 0)
            {
                throw new CheckoutException(CheckoutErrorCode.CouponEmptyComposition);
            }

            Dictionary<int, DishDto> menu = dishes.GetAllDishes().ToDictionary(dish => dish.Id);
            decimal regularTotal = 0m;
            foreach (int dishId in dishIds)
            {
                DishDto dish;
                if (!menu.TryGetValue(dishId, out dish))
                {
                    throw new CheckoutException(CheckoutErrorCode.CouponDishNotFound);
                }
                regularTotal += dish.Price;
            }
            if (request.FixedPrice >= regularTotal)
            {
                throw new CheckoutException(CheckoutErrorCode.CouponPriceTooHigh);
            }

            db.BeginTransaction();
            try
            {
                int id = db.Coupons.CreateCoupon(new tablecoupon
                {
                    fixedprice = request.FixedPrice,
                    validuntil = request.ValidUntil
                }, dishIds);
                db.Commit();
                return id;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        public CouponDto GetCouponForOrder(int couponId)
        {
            tablecoupon row = db.Coupons.GetCoupons().FirstOrDefault(coupon => coupon.id == couponId);
            if (row == null)
            {
                throw new CheckoutException(CheckoutErrorCode.CouponNotFound);
            }
            if (row.validuntil <= db.Orders.GetDatabaseTime())
            {
                throw new CheckoutException(CheckoutErrorCode.CouponExpired);
            }
            return Map(row, dishes.GetAllDishes().ToDictionary(dish => dish.Id));
        }

        public void DeleteCoupon(string administratorLogin, int couponId)
        {
            EnsureAdministrator(administratorLogin);
            if (!db.Coupons.DeleteCoupon(couponId))
            {
                throw new CheckoutException(CheckoutErrorCode.CouponNotFound);
            }
        }

        private List<CouponDto> LoadCoupons(DateTime now, bool onlyValid)
        {
            Dictionary<int, DishDto> menu = dishes.GetAllDishes().ToDictionary(dish => dish.Id);
            var result = new List<CouponDto>();
            foreach (tablecoupon row in db.Coupons.GetCoupons())
            {
                if (!onlyValid || row.validuntil > now)
                {
                    result.Add(Map(row, menu));
                }
            }
            return result;
        }

        private CouponDto Map(tablecoupon row, Dictionary<int, DishDto> menu)
        {
            var coupon = new CouponDto
            {
                Id = row.id,
                FixedPrice = row.fixedprice,
                ValidUntil = row.validuntil
            };
            foreach (int dishId in db.Coupons.GetCouponDishIds(row.id))
            {
                DishDto dish;
                if (!menu.TryGetValue(dishId, out dish))
                {
                    throw new CheckoutException(CheckoutErrorCode.CouponDishNotFound);
                }
                coupon.Dishes.Add(dish);
            }
            if (coupon.Dishes.Count == 0)
            {
                throw new CheckoutException(CheckoutErrorCode.CouponEmptyComposition);
            }
            return coupon;
        }

        private void EnsureAdministrator(string administratorLogin)
        {
            short? role = db.Accounts.GetRole(administratorLogin);
            if (!AccessRules.CanManage(role, administratorLogin))
            {
                throw new CheckoutException(CheckoutErrorCode.CouponAccessDenied);
            }
        }
    }
}
