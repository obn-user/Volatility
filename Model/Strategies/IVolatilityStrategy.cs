using Test.Model.DataFormat;

namespace Test.Model.Strategies
{
    public interface IVolatilityStrategy
    {
        string Title { get; }
        PlotData Run(VolatilityStrategyOptions options);
    }
}
