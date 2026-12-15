using Test.Model.DataFormat;
using Test.Model.Services;

namespace Test.Model.Strategies
{
    public class BiDirectionStrategy : VolatilityStrategyBase
    {
        public BiDirectionStrategy(ICandleRepository candleRepository)
            : base(candleRepository)
        {
        }

        public override string Title => "Двусторонняя с переворотом (от границ канала)";

        protected override Trade ExecuteBarLogic(
            int barIndex,
            Candle candle,
            decimal sma,
            decimal lowerBand,
            decimal upperBand,
            VolatilityStrategyOptions options,
            ref decimal cash,
            ref decimal contracts)
        {
            // Касание верхней границы: вход в шорт или переворот из лонга в шорт
            if (candle.High >= upperBand)
            {
                if (contracts == 0m && cash > options.InitialMargin)
                {
                    contracts = -cash / options.InitialMargin;
                    cash -= contracts * upperBand;

                    return new Trade(
                        barIndex,
                        options.SecurityCode,
                        candle.DateTime,
                        upperBand,
                        contracts,
                        upperBand * Math.Abs(contracts));
                }

                if (contracts > 0m)
                {
                    decimal previousContracts = contracts;
                    cash += previousContracts * upperBand;

                    decimal newContracts = -cash / options.InitialMargin;
                    cash -= newContracts * upperBand;

                    decimal deltaVolume = newContracts - previousContracts;
                    contracts = newContracts;

                    return new Trade(
                        barIndex,
                        options.SecurityCode,
                        candle.DateTime,
                        upperBand,
                        deltaVolume,
                        upperBand * Math.Abs(deltaVolume));
                }
            }

            // Касание нижней границы: вход в лонг или переворот из шорта в лонг
            if (candle.Low <= lowerBand)
            {
                if (contracts == 0m && cash > options.InitialMargin)
                {
                    contracts = cash / options.InitialMargin;
                    cash -= contracts * lowerBand;

                    return new Trade(
                        barIndex,
                        options.SecurityCode,
                        candle.DateTime,
                        lowerBand,
                        contracts,
                        lowerBand * contracts);
                }

                if (contracts < 0m)
                {
                    decimal previousContracts = contracts;
                    cash += previousContracts * lowerBand;

                    decimal newContracts = cash / options.InitialMargin;
                    cash -= newContracts * lowerBand;

                    decimal deltaVolume = newContracts - previousContracts;
                    contracts = newContracts;

                    return new Trade(
                        barIndex,
                        options.SecurityCode,
                        candle.DateTime,
                        lowerBand,
                        deltaVolume,
                        lowerBand * Math.Abs(deltaVolume));
                }
            }

            return new Trade(barIndex, options.SecurityCode, candle.DateTime, 0m, 0m, 0m);
        }
    }
}
