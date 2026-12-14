namespace Test.Model.Services
{
    public interface IMoexDataDownloader
    {
        Task<string> DownloadHistoryToCsvAsync(
            string ticker,
            DateTime fromDate,
            int interval,
            string saveFilePath,
            IProgress<string>? progress = null,
            CancellationToken cancellationToken = default);
    }
}
