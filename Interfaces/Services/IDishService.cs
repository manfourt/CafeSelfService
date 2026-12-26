using System.Collections.Generic;
using CafeSelfService.DTO;

namespace CafeSelfService.Interfaces.Services
{
    public interface IDishService
    {
        List<DishDto> GetAllDishes();
        List<DishDto> GetPricedDishes(string customerLogin);
    }
}
