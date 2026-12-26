using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Errors;
using CafeSelfService.Models;
using CafeSelfService.Services;
using OxyPlot;

namespace CafeSelfService.ViewModels
{
    public class StatisticsViewModel : INotifyPropertyChanged
    {
        private readonly IStoreModel storeModel;
        private readonly string requesterLogin;
        private DateTime? startDate;
        private DateTime? endDate;
        private decimal revenue;
        private PlotModel popularityModel;
        private PlotModel weekdaysModel;
        private bool hasPopularityData;
        private bool hasWeekdayData;
        private string error = "";
        private string statusMessage = "";
        private StatisticsReportDto report;

        public StatisticsViewModel(IStoreModel storeModel, string requesterLogin)
        {
            this.storeModel = storeModel ?? throw new ArgumentNullException(nameof(storeModel));
            this.requesterLogin = requesterLogin;
            DateTime today = DateTime.Today;
            startDate = new DateTime(today.Year, today.Month, 1);
            endDate = today;
            BuildCommand = new RelayCommand(parameter => Build());
            ExportPdfCommand = new RelayCommand(parameter => ExportPdf(), parameter => report != null);
        }

        public RelayCommand BuildCommand { get; }
        public RelayCommand ExportPdfCommand { get; }
        public DateTime? StartDate { get { return startDate; } set { SetField(ref startDate, value); } }
        public DateTime? EndDate { get { return endDate; } set { SetField(ref endDate, value); } }
        public decimal Revenue { get { return revenue; } private set { SetField(ref revenue, value); } }
        public PlotModel PopularityModel { get { return popularityModel; } private set { SetField(ref popularityModel, value); } }
        public PlotModel WeekdaysModel { get { return weekdaysModel; } private set { SetField(ref weekdaysModel, value); } }
        public bool HasPopularityData { get { return hasPopularityData; } private set { SetField(ref hasPopularityData, value); } }
        public bool HasWeekdayData { get { return hasWeekdayData; } private set { SetField(ref hasWeekdayData, value); } }
        public string Error { get { return error; } private set { SetField(ref error, value ?? ""); } }
        public string StatusMessage { get { return statusMessage; } private set { SetField(ref statusMessage, value ?? ""); } }

        public void Build()
        {
            Error = "";
            StatusMessage = "";
            if (!StartDate.HasValue || !EndDate.HasValue)
            {
                ClearReport();
                Error = "Выберите начало и окончание периода.";
                return;
            }
            if (EndDate.Value.Date < StartDate.Value.Date)
            {
                ClearReport();
                Error = "Дата окончания не может быть раньше даты начала.";
                return;
            }

            try
            {
                StatisticsReportDto result = storeModel.GetStatistics(requesterLogin, StartDate.Value.Date, EndDate.Value.Date);
                report = result;
                Revenue = result.Revenue;
                HasPopularityData = result.PopularDishes.Any(item => item.QuantitySold > 0);
                HasWeekdayData = result.Weekdays.Any(item => item.OrdersCount > 0);
                PopularityModel = HasPopularityData ? StatisticsChartFactory.BuildPopularity(result.PopularDishes) : StatisticsChartFactory.CreateEmpty();
                WeekdaysModel = HasWeekdayData ? StatisticsChartFactory.BuildWeekdays(result.Weekdays) : StatisticsChartFactory.CreateEmpty();
            }
            catch (CheckoutException ex)
            {
                ClearReport();
                Error = UserMessageMapper.FromCheckoutError(ex.ErrorCode);
            }
            catch (Exception)
            {
                ClearReport();
                Error = "Не удалось рассчитать статистику. Проверьте подключение к базе данных.";
            }
            CommandManager.InvalidateRequerySuggested();
        }

        private void ExportPdf()
        {
            Error = "";
            StatusMessage = "";
            if (report == null)
            {
                Error = "Сначала постройте статистику.";
                return;
            }

            try
            {
                string fileName = string.Format("Статистика_{0:yyyyMMdd}_{1:yyyyMMdd}_{2:HHmmss}.pdf", report.From, report.To, DateTime.Now);
                string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "info");
                Directory.CreateDirectory(directory);
                string path = Path.Combine(directory, fileName);
                storeModel.ExportStatisticsPdf(report, path);
                StatusMessage = "PDF-отчёт сохранён: " + path;
            }
            catch (Exception)
            {
                Error = "Не удалось сохранить PDF-отчёт.";
            }
        }

        private void ClearReport()
        {
            report = null;
            Revenue = 0m;
            HasPopularityData = false;
            HasWeekdayData = false;
            PopularityModel = null;
            WeekdaysModel = null;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return;
            }
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
