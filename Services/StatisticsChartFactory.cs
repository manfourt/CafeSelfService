using System.Collections.Generic;
using CafeSelfService.DTO;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace CafeSelfService.Services
{
    // Общая настройка OxyPlot для экрана статистики и её PDF-версии.
    public static class StatisticsChartFactory
    {
        private const string AppFont = "Rubik";
        private static readonly OxyColor DarkGreen = OxyColor.FromRgb(24, 63, 50);
        private static readonly OxyColor BarColor = OxyColor.FromRgb(40, 86, 61);
        private static readonly OxyColor Cream = OxyColor.FromRgb(255, 248, 229);
        private static readonly OxyColor Muted = OxyColor.FromRgb(112, 118, 93);
        private static readonly OxyColor GridColor = OxyColor.FromRgb(232, 222, 196);

        public static PlotModel CreateEmpty()
        {
            return new PlotModel
            {
                Background = OxyColors.Transparent,
                PlotAreaBackground = OxyColors.Transparent,
                PlotAreaBorderThickness = new OxyThickness(0),
                DefaultFont = AppFont,
                DefaultFontSize = 12,
                TextColor = DarkGreen,
                IsLegendVisible = false,
                Padding = new OxyThickness(6, 6, 10, 4)
            };
        }

        public static PlotModel BuildPopularity(IReadOnlyList<DishPopularityDto> items)
        {
            PlotModel model = CreateEmpty();
            CategoryAxis categories = CreateCategoryAxis(AxisPosition.Left, 0.35);
            var bars = new BarSeries
            {
                FillColor = BarColor,
                StrokeThickness = 0,
                LabelPlacement = LabelPlacement.Outside,
                LabelFormatString = "{0:0}",
                LabelMargin = 8,
                LabelColor = DarkGreen,
                FontSize = 11.5
            };

            // CategoryAxis рисует первую категорию снизу, поэтому лидер идёт последним.
            for (int i = items.Count - 1; i >= 0; i--)
            {
                categories.Labels.Add(items[i].DishName ?? "");
                bars.Items.Add(new BarItem(items[i].QuantitySold));
            }

            model.Axes.Add(categories);
            model.Axes.Add(CreateValueAxis(AxisPosition.Bottom, 0.16));
            model.Series.Add(bars);
            return model;
        }

        public static PlotModel BuildWeekdays(IReadOnlyList<WeekdayOrdersDto> items)
        {
            PlotModel model = CreateEmpty();
            CategoryAxis categories = CreateCategoryAxis(AxisPosition.Bottom, 0.5);
            var line = new LineSeries
            {
                Color = BarColor,
                StrokeThickness = 2.8,
                MarkerType = MarkerType.Circle,
                MarkerSize = 5,
                MarkerFill = Cream,
                MarkerStroke = BarColor,
                MarkerStrokeThickness = 2.0,
                TextColor = DarkGreen,
                FontSize = 11.5
            };

            for (int i = 0; i < items.Count; i++)
            {
                categories.Labels.Add(items[i].DayName ?? "");
                line.Points.Add(new DataPoint(i, items[i].OrdersCount));
            }

            model.Axes.Add(categories);
            model.Axes.Add(CreateValueAxis(AxisPosition.Left, 0.14));
            model.Series.Add(line);
            return model;
        }

        private static CategoryAxis CreateCategoryAxis(AxisPosition position, double gapWidth)
        {
            return new CategoryAxis
            {
                Position = position,
                GapWidth = gapWidth,
                FontSize = 12,
                TextColor = DarkGreen,
                TickStyle = TickStyle.None,
                AxislineStyle = LineStyle.None,
                IsZoomEnabled = false,
                IsPanEnabled = false
            };
        }

        private static LinearAxis CreateValueAxis(AxisPosition position, double maximumPadding)
        {
            return new LinearAxis
            {
                Position = position,
                Minimum = 0,
                MinimumPadding = 0,
                MaximumPadding = maximumPadding,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = GridColor,
                MinorGridlineStyle = LineStyle.None,
                AxislineStyle = LineStyle.None,
                TickStyle = TickStyle.None,
                TextColor = Muted,
                FontSize = 11,
                StringFormat = "0",
                IsZoomEnabled = false,
                IsPanEnabled = false
            };
        }
    }
}
