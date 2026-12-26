using System.Collections.Generic;
using CafeSelfService.DomainModel;

namespace CafeSelfService.Interfaces.Repository
{
    public interface ICouponRepository
    {
        List<tablecoupon> GetCoupons();
        List<int> GetCouponDishIds(int couponId);
        int CreateCoupon(tablecoupon coupon, IEnumerable<int> dishIds);
        bool DeleteCoupon(int couponId);
    }
}
