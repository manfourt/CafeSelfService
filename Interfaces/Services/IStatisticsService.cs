using System;
using CafeSelfService.DTO;

namespace CafeSelfService.Interfaces.Services
{
    public interface IStatisticsService
    {
        StatisticsReportDto GetReport(string requesterLogin, DateTime fromDate, DateTime toDate);
        void ExportPdf(StatisticsReportDto report, string filePath);
    }
}
