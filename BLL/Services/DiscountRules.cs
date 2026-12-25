using System;
using System.Collections.Generic;
using System.Linq;
using CafeSelfService.DTO;

namespace CafeSelfService.BLL.Services
{
    // Автоматическая скидка на три любимых блюда клиента за последние 30 дней.
    public static class DiscountRules
    {
        public const int HistoryDays = 30;
        public const int TopDishCount = 3;
        public const decimal WeekdayBonusPercent = 3m;
        public const decimal MaximumPercent = 13m;

        public static decimal GetBasePercent(int orderCount)
        {
            if (orderCount <= 0)
            {
                return 0m;
            }
            if (orderCount == 1)
            {
                return 3m;
            }
            if (orderCount <= 3)
            {
                return 5m;
            }
            if (orderCount <= 6)
            {
                return 8m;
            }
            return 10m;
        }

        public static decimal GetPercent(int orderCount, DateTime checkoutTime)
        {
            decimal basePercent = GetBasePercent(orderCount);
            if (basePercent == 0m || checkoutTime.DayOfWeek == DayOfWeek.Saturday || checkoutTime.DayOfWeek == DayOfWeek.Sunday)
            {
                return basePercent;
            }

            return Math.Min(basePercent + WeekdayBonusPercent, MaximumPercent);
        }

        public static List<DishPurchaseStatsDto> SelectTopDishes(IEnumerable<DishPurchaseStatsDto> history)
        {
            if (history == null)
            {
                return new List<DishPurchaseStatsDto>();
            }

            return history
                .Where(item => item != null && item.OrderCount > 0)
                .OrderByDescending(item => item.OrderCount)
                .ThenByDescending(item => item.Quantity)
                .ThenByDescending(item => item.LastPurchasedAt)
                .ThenBy(item => item.DishId)
                .Take(TopDishCount)
                .ToList();
        }

        // Возвращает проценты только для трёх самых часто покупаемых блюд.
        public static Dictionary<int, decimal> GetFavouriteDiscounts(IEnumerable<DishPurchaseStatsDto> history, DateTime checkoutTime)
        {
            var result = new Dictionary<int, decimal>();
            foreach (DishPurchaseStatsDto item in SelectTopDishes(history))
            {
                decimal percent = GetPercent(item.OrderCount, checkoutTime);
                if (percent > 0m)
                {
                    result[item.DishId] = percent;
                }
            }
            return result;
        }

        public static decimal CalculateLineDiscount(decimal price, int quantity, decimal percent)
        {
            if (price <= 0m || quantity <= 0 || percent <= 0m)
            {
                return 0m;
            }

            return Math.Round(price * quantity * percent / 100m, 2, MidpointRounding.AwayFromZero);
        }
    }
}
