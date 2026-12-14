using CsvHelper;
using System.Globalization;
using System.IO;
using Test.Model.DataFormat;

namespace Test.Model.Services
{
    public class CsvCandleRepository : ICandleRepository
    {
        public List<Candle> LoadFromCsv(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            var rawRecords = csv.GetRecords<CSVinput>().ToList();

            var numFormat = new NumberFormatInfo { NumberDecimalSeparator = "." };
            var result = new List<Candle>(rawRecords.Count);

            for (int index = 0; index < rawRecords.Count; index++)
            {
                var item = rawRecords[index];
                DateTime.TryParseExact(
                    $"{item.Date}{item.Time}",
                    "yyyyMMddHHmmss",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var parsedDate);

                result.Add(new Candle
                {
                    Id = index,
                    Ticker = item.Ticker,
                    Period = item.Period,
                    DateTime = parsedDate,
                    Open = decimal.Parse(item.Open, numFormat),
                    High = decimal.Parse(item.High, numFormat),
                    Low = decimal.Parse(item.Low, numFormat),
                    Close = decimal.Parse(item.Close, numFormat),
                    Volume = decimal.Parse(item.Volume, numFormat)
                });
            }

            return result;
        }
    }
}
