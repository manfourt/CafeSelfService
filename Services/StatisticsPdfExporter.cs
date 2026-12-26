using System;
using System.Globalization;
using System.IO;
using System.Linq;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Services;
using OxyPlot.Wpf;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace CafeSelfService.Services
{
    // Простой текстовый PDF: выручка и две диаграммы, отрисованные OxyPlot.
    public class StatisticsPdfExporter : IStatisticsPdfExporter
    {
        private const double PageWidth = 841.89;
        private const double PageHeight = 595.28;
        private const double Margin = 28;
        private const int ChartWidth = 900;
        private const int ChartHeight = 520;
        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

        public void Export(StatisticsReportDto report, string filePath)
        {
            if (report == null)
            {
                throw new ArgumentNullException(nameof(report));
            }

            bool hasDishes = report.PopularDishes != null && report.PopularDishes.Any(item => item.QuantitySold > 0);
            bool hasOrders = report.Weekdays != null && report.Weekdays.Any(item => item.OrdersCount > 0);
            using (MemoryStream popularity = hasDishes ? Render(StatisticsChartFactory.BuildPopularity(report.PopularDishes)) : null)
            using (MemoryStream weekdays = hasOrders ? Render(StatisticsChartFactory.BuildWeekdays(report.Weekdays)) : null)
            using (var document = new PdfDocument())
            {
                PdfPage page = document.AddPage();
                page.Width = XUnit.FromPoint(PageWidth);
                page.Height = XUnit.FromPoint(PageHeight);
                using (XGraphics graphics = XGraphics.FromPdfPage(page))
                {
                    Draw(graphics, report, popularity, weekdays);
                }
                document.Save(filePath);
            }
        }

        private static MemoryStream Render(OxyPlot.PlotModel model)
        {
            var exporter = new PngExporter { Width = ChartWidth, Height = ChartHeight };
            var stream = new MemoryStream();
            exporter.Export(model, stream);
            stream.Position = 0;
            return stream;
        }

        private static void Draw(XGraphics graphics, StatisticsReportDto report, MemoryStream popularity, MemoryStream weekdays)
        {
            var titleFont = new XFont("Segoe UI", 22, XFontStyleEx.Bold);
            var textFont = new XFont("Segoe UI", 12, XFontStyleEx.Regular);
            var headingFont = new XFont("Segoe UI", 13, XFontStyleEx.Bold);

            graphics.DrawString("Статистика продаж", titleFont, XBrushes.Black, Margin, 20);
            graphics.DrawString(string.Format(Culture, "Период: {0:dd.MM.yyyy} — {1:dd.MM.yyyy}", report.From, report.To), textFont, XBrushes.Black, Margin, 54);
            graphics.DrawString(string.Format(Culture, "Выручка: {0:N2} ₽", report.Revenue), textFont, XBrushes.Black, Margin, 76);

            double gap = 20;
            double chartWidth = (PageWidth - Margin * 2 - gap) / 2;
            double chartHeight = chartWidth * ChartHeight / ChartWidth;
            double rightX = Margin + chartWidth + gap;
            double chartY = 126;

            graphics.DrawString("Популярность блюд", headingFont, XBrushes.Black, Margin, 102);
            graphics.DrawString("Заказы по дням недели", headingFont, XBrushes.Black, rightX, 102);
            DrawChart(graphics, popularity, Margin, chartY, chartWidth, chartHeight, textFont);
            DrawChart(graphics, weekdays, rightX, chartY, chartWidth, chartHeight, textFont);
        }

        private static void DrawChart(XGraphics graphics, MemoryStream imageStream, double x, double y, double width, double height, XFont font)
        {
            if (imageStream == null)
            {
                graphics.DrawString("Нет оплаченных заказов за период", font, XBrushes.Black, x, y);
                return;
            }

            using (XImage image = XImage.FromStream(imageStream))
            {
                graphics.DrawImage(image, x, y, width, height);
            }
        }
    }
}
