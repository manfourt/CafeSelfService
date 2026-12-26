using System;
using System.Collections.Generic;
using CafeSelfService.DomainModel;
using CafeSelfService.DTO;

namespace CafeSelfService.Interfaces.Repository
{
    public interface IOrderRepository : IRepository<tableorder>
    {
        // Скидка и бонусы клиента.
        CustomerBenefitsDto GetCustomerBenefits(string login);
        DateTime GetDatabaseTime();
        List<DishPurchaseStatsDto> GetDishPurchaseStats(string login, DateTime from, DateTime to);
        decimal GetRevenue(DateTime from, DateTime toExclusive);
        List<DishPopularityDto> GetDishPopularity(DateTime from, DateTime toExclusive, int limit);
        List<WeekdayOrdersDto> GetWeekdayOrders(DateTime from, DateTime toExclusive);

        // Заказы для администратора и сохранение состава позиций.
        List<tableorder> GetPaidOrdersForAdministrator();
        bool TryChangeOrderStatus(int id, OrderStatusDto expected, OrderStatusDto next);
        void SaveOrderItemIngredients(int orderItemId, IEnumerable<OrderIngredientDto> ingredients);
    }
}
