using System;
using System.Collections.Generic;
using CafeSelfService.DTO;

namespace CafeSelfService.Models
{
    // Модель кассы: блюда, корзина, оплата и заказы.
    public interface IStoreModel
    {
        List<DishDto> LoadDishes(string customerLogin);
        decimal GetBonusBalance(string login);
        StatisticsReportDto GetStatistics(string requesterLogin, DateTime fromDate, DateTime toDate);
        void ExportStatisticsPdf(StatisticsReportDto report, string filePath);
        OrderDto CreateOrder(string login);
        OrderDto GetCurrentOrder();
        bool CanAddDish(DishDto dish, IReadOnlyList<OrderIngredientDto> includedIngredients);
        OrderDto AddDish(DishDto dish, IReadOnlyList<OrderIngredientDto> includedIngredients);
        OrderDto RemoveItem(int lineId);
        bool CanChangeQuantity(int lineId, int quantity);
        OrderDto ChangeQuantity(int lineId, int quantity);
        IReadOnlyList<CouponDto> GetAvailableCoupons();
        IReadOnlyList<CouponDto> GetAllCoupons(string administratorLogin);
        int CreateCoupon(string administratorLogin, CreateCouponDto request);
        void DeleteCoupon(string administratorLogin, int couponId);
        OrderDto AddCoupon(int couponId);
        OrderDto RemoveCoupon();
        CheckoutQuoteDto BeginCheckout();
        OrderDto ReturnToCart();
        PaymentResultDto ConfirmPayment(CheckoutQuoteDto quote, PaymentType type, bool useBonus, CardDetailsDto card, bool needReceipt);
        void CancelOrder();
        IReadOnlyList<OrderSummaryDto> GetOrders(string administratorLogin);
        void AdvanceOrder(string administratorLogin, int id, OrderStatusDto status);
    }
}
