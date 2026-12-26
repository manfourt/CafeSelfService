using System;
using System.Collections.Generic;
using System.Linq;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Errors;
using CafeSelfService.Interfaces.Repository;
using CafeSelfService.Interfaces.Services;

namespace CafeSelfService.BLL.Services
{
    public class StatisticsService : IStatisticsService
    {
        private const int TopDishCount = 10;
        private static readonly string[] WeekdayNames = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };

        private readonly IDbRepos db;
        private readonly IStatisticsPdfExporter pdfExporter;

        public StatisticsService(IDbRepos repos, IStatisticsPdfExporter pdfExporter)
        {
            db = repos;
            this.pdfExporter = pdfExporter;
        }

        public StatisticsReportDto GetReport(string requesterLogin, DateTime fromDate, DateTime toDate)
        {
            short? role = db.Accounts.GetRole(requesterLogin);
            if (!AccessRules.CanManage(role, requesterLogin))
            {
                throw new CheckoutException(CheckoutErrorCode.StatisticsAccessDenied);
            }

            DateTime from = fromDate.Date;
            DateTime to = toDate.Date;
            if (to < from)
            {
                throw new CheckoutException(CheckoutErrorCode.StatisticsInvalidPeriod);
            }

            DateTime toExclusive = to.AddDays(1);
            List<WeekdayOrdersDto> daily = db.Orders.GetWeekdayOrders(from, toExclusive);

            var report = new StatisticsReportDto
            {
                From = from,
                To = to,
                Revenue = db.Orders.GetRevenue(from, toExclusive),
                PopularDishes = db.Orders.GetDishPopularity(from, toExclusive, TopDishCount)
            };

            for (int day = 1; day <= 7; day++)
            {
                WeekdayOrdersDto found = daily.FirstOrDefault(item => item.DayNumber == day);
                report.Weekdays.Add(new WeekdayOrdersDto
                {
                    DayNumber = day,
                    DayName = WeekdayNames[day - 1],
                    OrdersCount = found == null ? 0 : found.OrdersCount
                });
            }
            return report;
        }

        public void ExportPdf(StatisticsReportDto report, string filePath)
        {
            if (report == null)
            {
                throw new ArgumentNullException(nameof(report));
            }
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Не указан путь для сохранения PDF.", nameof(filePath));
            }
            pdfExporter.Export(report, filePath);
        }
    }
}
