using System.Collections.Generic;
using CafeSelfService.DTO;

namespace CafeSelfService.Interfaces.Services
{
    // Купоны: готовые наборы блюд по фиксированной цене.
    public interface ICouponService
    {
        IReadOnlyList<CouponDto> GetAvailableCoupons();
        IReadOnlyList<CouponDto> GetAllCoupons(string administratorLogin);
        int CreateCoupon(string administratorLogin, CreateCouponDto request);
        CouponDto GetCouponForOrder(int couponId);
    }
}
