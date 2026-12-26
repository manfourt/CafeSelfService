using System.Collections.Generic;
using CafeSelfService.DTO;

namespace CafeSelfService.Interfaces.Services
{
    // Расчёт отображаемых цен со скидками выполняет BLL.
    public interface IPricingService
    {
        IReadOnlyList<DishDiscountPreviewDto> GetActiveDiscounts(string customerLogin);
        void ApplyMenuPricing(string customerLogin, IEnumerable<DishDto> dishes);
        void ApplyOrderPricing(string customerLogin, OrderDto order);
    }
}
