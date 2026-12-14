using Test.Model.DataFormat;
using Test.Model.Services;

namespace Test.Model.Strategies
{
    public class LongToAverageStrategy : VolatilityStrategyBase
    {
        public LongToAverageStrategy(ICandleRepository candleRepository) : base(candleRepository) { }

        public override string Title => "Лонг к средней (от нижней границы)";

        protected override Trade ExecuteBarLogic(
            int barIndex, Candle candle, decimal sma, decimal lowerBand, decimal upperBand,
            VolatilityStrategyOptions options, ref decimal cash, ref decimal contracts)
        {
            // Открытие лонга при касании нижней границы
            if (candle.Low < lowerBand && cash > options.InitialMargin && contracts == 0)
            {
                contracts = cash / options.InitialMargin;
                cash -= contracts * lowerBand;
                return new Trade(barIndex, options.SecurityCode, candle.DateTime, lowerBand, contracts, lowerBand * contracts);
            }

            // Закрытие лонга при возврате к средней
            if (candle.High > sma && contracts > 0)
            {
                decimal closedVolume = -contracts;
                cash += sma * contracts;
                contracts = 0;
                return new Trade(barIndex, options.SecurityCode, candle.DateTime, sma, closedVolume, sma * Math.Abs(closedVolume));
            }

            return new Trade(barIndex, options.SecurityCode, candle.DateTime, 0m, 0m, 0m);
        }
    }
}
