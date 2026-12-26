using CafeSelfService.DTO;

namespace CafeSelfService.Interfaces.Services
{
    public interface IStatisticsPdfExporter
    {
        void Export(StatisticsReportDto report, string filePath);
    }
}
