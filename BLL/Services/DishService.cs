using System.Collections.Generic;
using CafeSelfService.DomainModel;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Repository;
using CafeSelfService.Interfaces.Services;

namespace CafeSelfService.BLL.Services
{
    public class DishService : IDishService
    {
        private readonly IDbRepos db;

        // Получаем UnitOfWork из Ninject.
        public DishService(IDbRepos repos)
        {
            db = repos;
        }

        // Список блюд для меню.
        public List<DishDto> GetAllDishes()
        {
            List<DishDto> result = new List<DishDto>();
            foreach (tabledish dish in db.Dishes.GetList())
            {
                result.Add(new DishDto(dish));
            }
            return result;
        }
    }
}
