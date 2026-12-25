using System;

namespace CafeSelfService.DTO
{
    // Статистика покупок одного блюда клиентом за период.
    public class DishPurchaseStatsDto
    {
        public int DishId { get; set; }
        public string DishName { get; set; }
        public int OrderCount { get; set; }
        public int Quantity { get; set; }
        public DateTime LastPurchasedAt { get; set; }
    }

    // Процент, который сейчас действует на любимое блюдо клиента.
    public class DishDiscountPreviewDto
    {
        public int DishId { get; set; }
        public string DishName { get; set; }
        public decimal DiscountPercent { get; set; }
    }

    // Скидка на одну строку заказа.
    public class AutomaticDiscountLineDto
    {
        public int DishId { get; set; }
        public string DishName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal OriginalTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal PayableTotal { get; set; }
    }
}
