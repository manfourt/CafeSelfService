using System;
using System.Collections.Generic;

namespace CafeSelfService.DTO
{
    public class DishPopularityDto
    {
        public int DishId { get; set; }
        public string DishName { get; set; }
        public int QuantitySold { get; set; }
    }

    public class WeekdayOrdersDto
    {
        public int DayNumber { get; set; }
        public string DayName { get; set; }
        public int OrdersCount { get; set; }
    }

    public class StatisticsReportDto
    {
        public StatisticsReportDto()
        {
            PopularDishes = new List<DishPopularityDto>();
            Weekdays = new List<WeekdayOrdersDto>();
        }

        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public decimal Revenue { get; set; }
        public List<DishPopularityDto> PopularDishes { get; set; }
        public List<WeekdayOrdersDto> Weekdays { get; set; }
    }
}
