using Test.Model.DataFormat;

namespace Test.Model.Services
{
    public interface ICandleRepository
    {
        List<Candle> LoadFromCsv(string filePath);
    }
}
