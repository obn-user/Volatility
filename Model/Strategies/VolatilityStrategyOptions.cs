namespace Test.Model.Strategies
{
    public record VolatilityStrategyOptions
    {
        public string FileName { get; init; } = "SiU6_history.csv";
        public string SecurityCode { get; init; } = "Si";
        public decimal InitialDeposit { get; init; } = 20_000m;
        public decimal InitialContracts { get; init; } = 0m;
        public decimal InitialMargin { get; init; }= 10_000m;
        public int Period { get; init; } = 200;
        public decimal NumberOfStandardDeviations { get; init; } = 1m;
    }
}
