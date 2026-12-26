using System;
using System.Collections.Generic;
using System.IO;
using CafeSelfService.DomainModel;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Repository;
using CafeSelfService.Interfaces.Services;

namespace CafeSelfService.BLL.Services
{
    public class DishService : IDishService
    {
        private static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png" };
        private readonly IDbRepos db;
        private readonly IPricingService pricing;

        // Получаем UnitOfWork из Ninject.
        public DishService(IDbRepos repos, IPricingService pricing)
        {
            db = repos;
            this.pricing = pricing;
        }

        // Список блюд для меню.
        public List<DishDto> GetAllDishes()
        {
            List<DishDto> result = new List<DishDto>();
            foreach (tabledish dish in db.Dishes.GetList())
            {
                var dto = new DishDto(dish);
                dto.ImagePath = FindDishImage(dish.id);
                dto.HasImage = dto.ImagePath != null;
                result.Add(dto);
            }
            return result;
        }

        public List<DishDto> GetPricedDishes(string customerLogin)
        {
            List<DishDto> result = GetAllDishes();
            pricing.ApplyMenuPricing(customerLogin, result);
            return result;
        }

        private static string FindDishImage(int dishId)
        {
            string directory = FindImagesDirectory();
            foreach (string extension in ImageExtensions)
            {
                string path = Path.Combine(directory, dishId + extension);
                if (File.Exists(path))
                {
                    return path;
                }
            }
            return null;
        }

        // Ищем Images\Dishes в проекте, а для опубликованного приложения — рядом с exe.
        private static string FindImagesDirectory()
        {
            DirectoryInfo directory = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            for (int level = 0; level < 5 && directory != null; level++, directory = directory.Parent)
            {
                string candidate = Path.Combine(directory.FullName, "Images", "Dishes");
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }
            }
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "Dishes");
        }
    }
}
