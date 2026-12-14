using Test.Model.DataFormat;
using Test.Model.Services;

namespace Test.Model.Strategies
{
    public abstract class VolatilityStrategyBase : IVolatilityStrategy
    {
        private readonly ICandleRepository _candleRepository;

        protected VolatilityStrategyBase(ICandleRepository candleRepository)
        {
            _candleRepository = candleRepository;
        }

        public abstract string Title { get; }

        public PlotData Run(VolatilityStrategyOptions options)
        {
            var candles = _candleRepository.LoadFromCsv(options.FileName);
            var trades = new List<Trade>(candles.Count);
            var smaSeries = new List<double>(candles.Count);
            var minBandSeries = new List<double>(candles.Count);
            var maxBandSeries = new List<double>(candles.Count);
            var dates = new List<double>(candles.Count);

            decimal contracts = options.InitialContracts;
            decimal cash = options.InitialDeposit;
            int period = options.Period;

            for (int i = 0; i < candles.Count; i++)
            {
                dates.Add(candles[i].DateTime.ToOADate());

                if (i < period)
                {
                    trades.Add(new Trade(i, options.SecurityCode, candles[i].DateTime, 0m, 0m, 0m));
                    smaSeries.Add(0);
                    minBandSeries.Add(0);
                    maxBandSeries.Add(0);
                    continue;
                }

                // Окно из ровно `period` предыдущих закрытых свечей [i - period .. i - 1]
                var window = new List<decimal>(period);
                for (int j = i - period; j < i; j++)
                {
                    window.Add(candles[j].Close);
                }

                decimal sma = MarketMath.SimpleAverage(window);
                decimal stdDev = MarketMath.StandardDeviation(window);
                decimal upperBand = sma + stdDev * options.NumberOfStandardDeviations;
                decimal lowerBand = sma - stdDev * options.NumberOfStandardDeviations;

                var trade = ExecuteBarLogic(
                    i, candles[i], sma, lowerBand, upperBand,
                    options, ref cash, ref contracts);

                trades.Add(trade);
                smaSeries.Add((double)sma);
                minBandSeries.Add((double)lowerBand);
                maxBandSeries.Add((double)upperBand);
            }

            var depositCurve = MarketMath.CalculateDepositCurve(options.InitialDeposit, trades, candles);

            var plotData = new PlotData
            {
                Dates = dates,
                Candles = MarketMath.ToOhlcList(candles)
            };

            plotData.plotIndicators.Add(new PlotIndicator { indicatorName = "Maximums", indicator = maxBandSeries });
            plotData.plotIndicators.Add(new PlotIndicator { indicatorName = "Minimums", indicator = minBandSeries });
            plotData.plotIndicators.Add(new PlotIndicator { indicatorName = "Deposit", indicator = depositCurve });
            plotData.plotIndicators.Add(new PlotIndicator { indicatorName = "Sma", indicator = smaSeries });

            return plotData;
        }

        protected abstract Trade ExecuteBarLogic(
            int barIndex,
            Candle currentCandle,
            decimal sma,
            decimal lowerBand,
            decimal upperBand,
            VolatilityStrategyOptions options,
            ref decimal cash,
            ref decimal contracts);
    }
}
