using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.IO;
using Test.Model.DataFormat;
using Test.Model.Services;
using Test.Model.Strategies;
using Test.Services;

namespace Test.ViewModel
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;

        public event Action<PlotData, string>? PlotUpdated;
        public event Action? PlotsCleared;

        public ObservableCollection<IVolatilityStrategy> Strategies { get; }

        [ObservableProperty]
        private string _filePath = string.Empty;


        [ObservableProperty]
        private IVolatilityStrategy? _selectedStrategy;

        [ObservableProperty]
        private string _numberOfStandardDeviations = "1";

        [ObservableProperty]
        private string _period = "200";

        private readonly IMoexDataDownloader _moexDownloader;

        [ObservableProperty]
        private string _ticker = "SiZ6";

        [ObservableProperty]
        private DateTime _fromDate = new(2026, 1, 1);

        [ObservableProperty]
        private int _selectedInterval = 60; // 1, 10, 60, 24

        [ObservableProperty]
        private string _downloadStatus = string.Empty;

        public int[] AvailableIntervals { get; } = new[] { 1, 10, 60, 24 };



        public MainViewModel
            (
       IEnumerable<IVolatilityStrategy> strategies,
       IDialogService dialogService,
       IMoexDataDownloader moexDownloader
            )
        {
            _dialogService = dialogService;
            _moexDownloader = moexDownloader;
            Strategies = new ObservableCollection<IVolatilityStrategy>(strategies);
            SelectedStrategy = Strategies.FirstOrDefault();
        }

        [RelayCommand]
        private void Plot()
        {

            if (string.IsNullOrWhiteSpace(FilePath) || !File.Exists(FilePath))
            {
                _dialogService.ShowWarning("Сначала выберите существующий CSV-файл с котировками.");
                return;
            }

            if (SelectedStrategy is null)
            {
                _dialogService.ShowWarning("Не выбрана торговая стратегия.");
                return;
            }

            if (!decimal.TryParse(NumberOfStandardDeviations, out var stdDev) || stdDev <= 0)
            {
                _dialogService.ShowWarning("Необходимо ввести положительное число стандартных отклонений. Выставлено значение 1.");
                NumberOfStandardDeviations = "1";
                stdDev = 1m;
            }

            if (!int.TryParse(Period, out var period) || period < 2)
            {
                _dialogService.ShowWarning("Необходимо ввести целое число (минимум 2) для периода. Выставлено значение 200.");
                Period = "200";
                period = 200;
            }

            try
            {
                var options = new VolatilityStrategyOptions
                {
                    FileName = FilePath,
                    NumberOfStandardDeviations = stdDev,
                    Period = period
                };

                var plotData = SelectedStrategy.Run(options);
                PlotUpdated?.Invoke(plotData, SelectedStrategy.Title);
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка при расчёте стратегии:\n{ex.Message}");
            }
        }

        [RelayCommand]
        private void BrowseFile()
        {
            var selectedPath = _dialogService.OpenCsvFile();
            if (!string.IsNullOrWhiteSpace(selectedPath))
            {
                FilePath = selectedPath;
            }
        }


        [RelayCommand]
        private void ClearPlot()
        {
            PlotsCleared?.Invoke();
        }

        [RelayCommand]
        private async Task DownloadFromMoexAsync()
        {
            if (string.IsNullOrWhiteSpace(Ticker))
            {
                _dialogService.ShowWarning("Введите тикер инструмента (например, SiZ6).");
                return;
            }

            try
            {
                var folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MarketData");
                Directory.CreateDirectory(folder);
                var targetFile = Path.Combine(folder, $"{Ticker.Trim()}_{SelectedInterval}m_history.csv");

                var progress = new Progress<string>(status => DownloadStatus = status);

                string savedPath = await _moexDownloader.DownloadHistoryToCsvAsync(
                    Ticker.Trim(), FromDate, SelectedInterval, targetFile, progress);

                // Сразу подставляем путь в текстовое поле — можно сразу нажимать "Рассчитать"!
                FilePath = savedPath;
            }
            catch (Exception ex)
            {
                DownloadStatus = "Ошибка выгрузки.";
                _dialogService.ShowError($"Не удалось выгрузить данные с MOEX:\n{ex.Message}");
            }
        }
    }
}
