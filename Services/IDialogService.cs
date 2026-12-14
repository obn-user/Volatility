namespace Test.Services
{
    public interface IDialogService
    {
        void ShowWarning(string message, string title = "Предупреждение");
        void ShowError(string message, string title = "Ошибка");

        string? OpenCsvFile();

    }
}
