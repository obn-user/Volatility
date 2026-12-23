using ScottPlot.Colormaps;
using ScottPlot.Plottables;
using System.Windows;
using Test.Model.DataFormat;
using Test.ViewModel;

namespace Test
{
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            viewModel.PlotUpdated += OnPlotUpdated;
            viewModel.PlotsCleared += OnPlotsCleared;
        }

        private void OnPlotUpdated(PlotData plotData, string title)
        {
            MainPlot.Plot.Clear();

            if (plotData.Candles != null)
            {
                MainPlot.Plot.Add.Candlestick(plotData.Candles);
            }

            foreach (var item in plotData.plotIndicators)
            {
                var line = MainPlot.Plot.Add.ScatterLine(plotData.Dates, item.indicator);
                
                line.LegendText = item.indicatorName;
                line.LineWidth = 1;
                line.MarkerSize = 4;
                line.Color = MainPlot.Plot.Add.GetNextColor();
            }

            MainPlot.Plot.Axes.DateTimeTicksBottom();
            MainPlot.Plot.ShowLegend();
            MainPlot.Plot.Title(title, 24);
            MainPlot.Plot.Axes.AutoScale();
            MainPlot.Refresh();
        }

        private void OnPlotsCleared()
        {
            MainPlot.Plot.Clear();
            MainPlot.Refresh();
        }
    }
}
