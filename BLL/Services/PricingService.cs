using System;
using System.Collections.Generic;
using System.Linq;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Repository;
using CafeSelfService.Interfaces.Services;

namespace CafeSelfService.BLL.Services
{
    // Единый расчёт отображаемых цен для меню и корзины.
    public class PricingService : IPricingService
    {
        private readonly IDbRepos db;

        public PricingService(IDbRepos repos)
        {
            db = repos;
        }

        public IReadOnlyList<DishDiscountPreviewDto> GetActiveDiscounts(string customerLogin)
        {
            var result = new List<DishDiscountPreviewDto>();
            if (db.Accounts.GetRole(customerLogin) != 0)
            {
                return result;
            }

            DateTime now = db.Orders.GetDatabaseTime();
            List<DishPurchaseStatsDto> history = db.Orders.GetDishPurchaseStats(
                customerLogin,
                now.AddDays(-DiscountRules.HistoryDays),
                now);
            foreach (DishPurchaseStatsDto item in DiscountRules.SelectTopDishes(history))
            {
                decimal percent = DiscountRules.GetPercent(item.OrderCount, now);
                if (percent > 0m)
                {
                    result.Add(new DishDiscountPreviewDto
                    {
                        DishId = item.DishId,
                        DishName = item.DishName,
                        DiscountPercent = percent
                    });
                }
            }
            return result;
        }

        public void ApplyMenuPricing(string customerLogin, IEnumerable<DishDto> dishes)
        {
            if (dishes == null)
            {
                return;
            }

            Dictionary<int, decimal> active = GetActiveDiscounts(customerLogin).ToDictionary(item => item.DishId, item => item.DiscountPercent);
            foreach (DishDto dish in dishes)
            {
                if (dish == null)
                {
                    continue;
                }

                decimal percent;
                decimal discount = active.TryGetValue(dish.Id, out percent)
                    ? DiscountRules.CalculateLineDiscount(dish.Price, 1, percent)
                    : 0m;
                dish.DiscountPercent = discount > 0m ? percent : 0m;
                dish.DiscountAmount = discount;
                dish.HasDiscount = discount > 0m;
                dish.FinalPrice = dish.Price - discount;
            }
        }

        public void ApplyOrderPricing(string customerLogin, OrderDto order)
        {
            if (order == null)
            {
                return;
            }

            Dictionary<int, decimal> active = order.Items != null && order.Items.Count > 0
                ? GetActiveDiscounts(customerLogin).ToDictionary(item => item.DishId, item => item.DiscountPercent)
                : new Dictionary<int, decimal>();
            decimal automaticDiscount = 0m;

            if (order.Items != null)
            {
                foreach (OrderItemDto item in order.Items)
                {
                    if (item == null)
                    {
                        continue;
                    }

                    decimal percent;
                    decimal discount = active.TryGetValue(item.DishId, out percent)
                        ? DiscountRules.CalculateLineDiscount(item.Price, item.Quantity, percent)
                        : 0m;
                    if (discount > 0m)
                    {
                        item.DiscountPercent = percent;
                        item.DiscountAmount = discount;
                        item.HasDiscount = true;
                        item.FinalTotal = item.Total - discount;
                        item.FinalPrice = item.Quantity > 0
                            ? decimal.Round(item.FinalTotal / item.Quantity, 2, MidpointRounding.AwayFromZero)
                            : item.Price;
                        automaticDiscount += discount;
                    }
                    else
                    {
                        item.DiscountPercent = 0m;
                        item.DiscountAmount = 0m;
                        item.HasDiscount = false;
                        item.FinalTotal = item.Total;
                        item.FinalPrice = item.Price;
                    }
                }
            }

            order.AutomaticDiscountAmount = automaticDiscount;
            order.PayableTotal = Math.Max(0m, order.TotalAmount - automaticDiscount);
            order.HasDiscount = automaticDiscount > 0m;
        }
    }
}
