using Microsoft.Win32;
using System.Windows;

namespace Test.Services
{
    public class WpfDialogService : IDialogService
    {
        public void ShowWarning(string message, string title = "Предупреждение")
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public void ShowError(string message, string title = "Ошибка")
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public string? OpenCsvFile()
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите файл с историческими свечами",
                Filter = "CSV файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                CheckFileExists = true
            };

            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }

    }
}
