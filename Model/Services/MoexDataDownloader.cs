using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Authentication;
using System.Text;
using System.Text.Json;

namespace Test.Model.Services
{
    public class MoexDataDownloader : IMoexDataDownloader
    {
        private readonly HttpClient _httpClient;

        public MoexDataDownloader()
        {
            var handler = new HttpClientHandler
            {
                SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
                // Принимаем сертификат НУЦ Минцифры для официального API Московской биржи
                ServerCertificateCustomValidationCallback = (request, cert, chain, errors) =>
                {
                    if (request?.RequestUri?.Host.EndsWith("moex.com", StringComparison.OrdinalIgnoreCase) == true)
                        return true;

                    return errors == System.Net.Security.SslPolicyErrors.None;
                }
            };

            _httpClient = new HttpClient(handler);
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
        }

        // ... остальной код класса без изменений ...
    



public async Task<string> DownloadHistoryToCsvAsync(
            string ticker,
            DateTime fromDate,
            int interval,
            string saveFilePath,
            IProgress<string>? progress = null,
            CancellationToken cancellationToken = default)
        {
            var allCandles = new List<MoexCandleDto>();
            int startOffset = 0;
            bool hasMoreData = true;
            string formattedFrom = fromDate.ToString("yyyy-MM-dd");

            progress?.Report($"Запуск выгрузки {ticker} с {formattedFrom}...");

            while (hasMoreData)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var uriBuilder = new UriBuilder("https://iss.moex.com")
                {
                    Path = $"iss/engines/futures/markets/forts/securities/{ticker}/candles.json",
                    Query = $"from={formattedFrom}&interval={interval}&start={startOffset}&board=RFUD"
                };

                using var response = await _httpClient.GetAsync(uriBuilder.Uri, cancellationToken);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync(cancellationToken);
                var chunk = ParseMoexCandles(json);

                if (chunk.Count == 0)
                {
                    hasMoreData = false;
                }
                else
                {
                    allCandles.AddRange(chunk);
                    startOffset += chunk.Count;
                    progress?.Report($"Загружено свечей: {allCandles.Count}...");
                    await Task.Delay(250, cancellationToken);
                }
            }

            if (allCandles.Count == 0)
                throw new InvalidOperationException($"По тикеру '{ticker}' за указанный период данные не найдены.");

            SaveToCsv(allCandles, saveFilePath, ticker, interval);
            progress?.Report($"Готово! Сохранено {allCandles.Count} свечей.");

            return Path.GetFullPath(saveFilePath);
        }

        private static List<MoexCandleDto> ParseMoexCandles(string jsonString)
        {
            var list = new List<MoexCandleDto>();
            using var doc = JsonDocument.Parse(jsonString);

            if (doc.RootElement.TryGetProperty("candles", out var candlesNode) &&
                candlesNode.TryGetProperty("data", out var dataNode))
            {
                foreach (var row in dataNode.EnumerateArray())
                {
                    list.Add(new MoexCandleDto
                    {
                        Open = row[0].GetDouble(),
                        Close = row[1].GetDouble(),
                        High = row[2].GetDouble(),
                        Low = row[3].GetDouble(),
                        Volume = row[5].GetDouble(),
                        Begin = row[6].GetString() ?? string.Empty
                    });
                }
            }
            return list;
        }

        private static void SaveToCsv(List<MoexCandleDto> candles, string filePath, string ticker, int interval)
        {
            using var writer = new StreamWriter(filePath, false, Encoding.UTF8);
            writer.WriteLine("Ticker,Period,Date,Time,Open,High,Low,Close,Volume");

            foreach (var c in candles)
            {
                if (DateTime.TryParse(c.Begin, out DateTime dt))
                {
                    writer.WriteLine(string.Format(CultureInfo.InvariantCulture,
                        "{0},{1},{2},{3},{4:F2},{5:F2},{6:F2},{7:F2},{8:F0}",
                        ticker, interval, dt.ToString("yyyyMMdd"), dt.ToString("HHmmss"),
                        c.Open, c.High, c.Low, c.Close, c.Volume));
                }
            }
        }

        private sealed class MoexCandleDto
        {
            public string Begin { get; set; } = string.Empty;
            public double Open { get; set; }
            public double High { get; set; }
            public double Low { get; set; }
            public double Close { get; set; }
            public double Volume { get; set; }
        }
    }
}
