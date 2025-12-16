using EquipmentSimulator.Desktop.Services;
using EquipmentSimulator.Desktop.ViewModels;
using EquipmentSimulator.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;

namespace EquipmentSimulator.Desktop
{
    public partial class App : Application
    {
        private readonly ServiceProvider _serviceProvider;

        public App()
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Сервисы
            services.AddSingleton<IApiService, ApiService>();
            services.AddSingleton<ISignalRService, SignalRService>();

            // ViewModels
            services.AddSingleton<EquipmentViewModel>();
            services.AddSingleton<JobsViewModel>();
            services.AddSingleton<MainViewModel>();

            // Окно
            services.AddSingleton<MainWindow>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();

            // Инициализируем SignalR после запуска окна
            var signalRService = _serviceProvider.GetRequiredService<ISignalRService>();
            _ = signalRService.ConnectAsync();

            base.OnStartup(e);
        }
    }
}