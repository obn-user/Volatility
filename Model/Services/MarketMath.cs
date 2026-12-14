using Test.Model.DataFormat;

namespace Test.Model.Services
{
    public static class MarketMath
    {
        public static decimal SimpleAverage(IReadOnlyList<decimal> values)
        {
            if (values.Count == 0) return 0m;
            decimal sum = 0m;
            for (int i = 0; i < values.Count; i++)
                sum += values[i];

            return sum / values.Count;
        }

        public static decimal StandardDeviation(IReadOnlyList<decimal> values)
        {
            if (values.Count == 0) return 0m;
            decimal avg = SimpleAverage(values);
            decimal varianceSum = 0m;

            for (int i = 0; i < values.Count; i++)
            {
                decimal diff = values[i] - avg;
                varianceSum += diff * diff;
            }

            return (decimal)Math.Sqrt((double)(varianceSum / values.Count));
        }

        public static List<double> CalculateDepositCurve(decimal startDeposit, IReadOnlyList<Trade> trades, IReadOnlyList<Candle> candles)
        {
            var curve = new List<double>(trades.Count);
            decimal cash = startDeposit;
            decimal position = 0m;

            for (int i = 0; i < trades.Count; i++)
            {
                position += trades[i].Volume;
                cash -= trades[i].Volume * trades[i].Price;
                curve.Add((double)(cash + position * candles[i].Close));
            }

            return curve;
        }

        public static List<ScottPlot.OHLC> ToOhlcList(IReadOnlyList<Candle> source)
        {
            var ohlc = new List<ScottPlot.OHLC>(source.Count);
            foreach (var c in source)
            {
                ohlc.Add(new ScottPlot.OHLC(
                    (double)c.Open,
                    (double)c.High,
                    (double)c.Low,
                    (double)c.Close,
                    c.DateTime,
                    TimeSpan.FromMinutes(1)));
            }
            return ohlc;
        }
    }
}
