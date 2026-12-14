using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using System.Windows;
using Test.Model.Services;
using Test.Model.Strategies;
using Test.Services;
using Test.ViewModel;

namespace Test
{
    public partial class App : Application
    {
        public IServiceProvider Services { get; }

        public App()
        {
            Services = ConfigureServices();
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // 1. Инфраструктура и сервисы
            services.AddSingleton<ICandleRepository, CsvCandleRepository>();
            services.AddSingleton<IDialogService, WpfDialogService>();
            services.AddSingleton<IMoexDataDownloader, MoexDataDownloader>();


            // 2. Автоматическая регистрация всех стратегий IVolatilityStrategy из текущей сборки
            var strategyTypes = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => typeof(IVolatilityStrategy).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

            foreach (var type in strategyTypes)
            {
                services.AddTransient(typeof(IVolatilityStrategy), type);
            }

            // 3. ViewModel и главное окно
            services.AddTransient<MainViewModel>();
            services.AddTransient<MainWindow>();

            return services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var mainWindow = Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}
