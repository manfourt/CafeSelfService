using System;
using CafeSelfService.DTO;

namespace CafeSelfService.BLL.Services
{
    // Допустимые переходы между статусами заказа.
    public static class OrderStatusRules
    {
        public static bool CanAdvance(OrderStatusDto status)
        {
            return status == OrderStatusDto.Paid
                || status == OrderStatusDto.Confirmed
                || status == OrderStatusDto.Ready;
        }

        public static OrderStatusDto Next(OrderStatusDto status)
        {
            switch (status)
            {
                case OrderStatusDto.Paid: return OrderStatusDto.Confirmed;
                case OrderStatusDto.Confirmed: return OrderStatusDto.Ready;
                case OrderStatusDto.Ready: return OrderStatusDto.Completed;
                default: throw new InvalidOperationException("The order has no next status.");
            }
        }
    }
}
