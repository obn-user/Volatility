using Test.Model.DataFormat;
using Test.Model.Services;

namespace Test.Model.Strategies
{
    public class ShortToAverageStrategy : VolatilityStrategyBase
    {
        public ShortToAverageStrategy(ICandleRepository candleRepository) : base(candleRepository) { }

        public override string Title => "Шорт к средней (от верхней границы)";

        protected override Trade ExecuteBarLogic(
            int barIndex, Candle candle, decimal sma, decimal lowerBand, decimal upperBand,
            VolatilityStrategyOptions options, ref decimal cash, ref decimal contracts)
        {
            // Открытие шорта при касании верхней границы
            if (candle.High >= upperBand && contracts == 0 && cash > options.InitialMargin)
            {
                contracts = -cash / options.InitialMargin;
                cash -= contracts * upperBand;
                return new Trade(barIndex, options.SecurityCode, candle.DateTime, upperBand, contracts, upperBand * contracts);
            }

            // Закрытие шорта при возврате к средней
            if (candle.Low <= sma && contracts < 0)
            {
                decimal closedVolume = -contracts;
                cash += sma * contracts;
                contracts = 0;
                return new Trade(barIndex, options.SecurityCode, candle.DateTime, sma, closedVolume, sma * closedVolume);
            }

            return new Trade(barIndex, options.SecurityCode, candle.DateTime, 0m, 0m, 0m);
        }
    }
}
