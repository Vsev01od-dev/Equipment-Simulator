using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EquipmentSimulator.Desktop.Services;
using EquipmentSimulator.Shared.Enums;
using EquipmentSimulator.Shared.Events;
using EquipmentSimulator.Shared.Models;
using System.Collections.ObjectModel;

namespace EquipmentSimulator.Desktop.ViewModels
{
    public partial class EquipmentViewModel : BaseViewModel
    {
        private readonly IApiService _apiService;
        private readonly ISignalRService _signalRService;

        // Свойства для привязки в XAML
        // [ObservableProperty]
        // private string _statusText = "Загрузка...";

        // [ObservableProperty]
        // private string _statusColor = "Gray";

        [ObservableProperty]
        private double _xPosition;

        [ObservableProperty]
        private double _yPosition;

        [ObservableProperty]
        private double _zPosition;

        [ObservableProperty]
        private double _temperature;

        [ObservableProperty]
        private double _vibrationLevel;

        public ObservableCollection<EquipmentEvent> RecentEvents { get; } = new();

        public EquipmentViewModel(IApiService apiService, ISignalRService signalRService)
        {
            _apiService = apiService;
            _signalRService = signalRService;

            Title = "ПАНЕЛЬ УПРАВЛЕНИЯ ОБОРУДОВАНИЕМ";
            StatusText = "Загрузка..."; // Инициализируем здесь
            StatusColor = "Gray";

            // Подписка на события от SignalR
            _signalRService.StatusUpdated += OnStatusUpdated;
            _signalRService.EventAdded += OnEventAdded;

            // Инициализация соединения с SignalR
            _ = InitializeAsync();
        }

        private async Task InitializeAsync()
        {
            try
            {
                await _signalRService.ConnectAsync();

                // Начальная загрузка
                await RefreshDataAsync();
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка: {ex.Message}";
                StatusColor = "Red";
            }
        }

        private void OnStatusUpdated(ProbeStation status)
        {
            System.Diagnostics.Debug.WriteLine($"OnStatusUpdated: Статус получен: {status.Status}");

            App.Current.Dispatcher.Invoke(() =>
            {
                XPosition = Math.Round(status.XPosition, 2);
                YPosition = Math.Round(status.YPosition, 2);
                ZPosition = Math.Round(status.ZPosition, 2);
                Temperature = Math.Round(status.Temperature, 1);
                VibrationLevel = Math.Round(status.VibrationLevel, 3);

                UpdateStatusProperties(status.Status);

                // Лог для отладки
                System.Diagnostics.Debug.WriteLine($"UI обновлен: X={XPosition}, Y={YPosition}, Статус={StatusText}");
            });
        }

        private void OnEventAdded(EquipmentEvent evt)
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                RecentEvents.Insert(0, evt);

                // Ограничиваем количество событий
                if (RecentEvents.Count > 10)
                    RecentEvents.RemoveAt(RecentEvents.Count - 1);
            });
        }

        private void UpdateStatusProperties(EquipmentStatus status)
        {
            StatusText = GetStatusText(status);

            StatusColor = status switch
            {
                EquipmentStatus.Off => "Gray",
                EquipmentStatus.Idle => "Green",
                EquipmentStatus.Running => "Blue",
                EquipmentStatus.Paused => "Orange",
                EquipmentStatus.Error => "Red",
                EquipmentStatus.EmergencyStop => "DarkRed",
                _ => "Gray"
            };
        }

        private string GetStatusText(EquipmentStatus status)
        {
            return status switch
            {
                EquipmentStatus.Off => "ВЫКЛЮЧЕНО",
                EquipmentStatus.Idle => "ГОТОВО К РАБОТЕ",
                EquipmentStatus.Running => "ВЫПОЛНЕНИЕ ЗАДАНИЯ",
                EquipmentStatus.Paused => "НА ПАУЗЕ",
                EquipmentStatus.Error => "ОШИБКА",
                EquipmentStatus.EmergencyStop => "АВАРИЙНЫЙ СТОП",
                _ => "НЕИЗВЕСТНО"
            };
        }

        [RelayCommand]
        private async Task StartEquipment()
        {
            System.Diagnostics.Debug.WriteLine("=== НАЖАТА КНОПКА ЗАПУСКА ===");

            IsBusy = true;
            StatusText = "Запуск...";

            try
            {
                System.Diagnostics.Debug.WriteLine("1. Вызываю API StartEquipmentAsync");
                await _apiService.StartEquipmentAsync();
                System.Diagnostics.Debug.WriteLine("2. API вызван успешно");

                // Принудительно обновляем статус
                await Task.Delay(500);
                await RefreshDataAsync();
                System.Diagnostics.Debug.WriteLine("3. Данные обновлены");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ОШИБКА: {ex.Message}");
                StatusText = $"Ошибка: {ex.Message}";
                StatusColor = "Red";
            }
            finally
            {
                IsBusy = false;
                System.Diagnostics.Debug.WriteLine("=== КОМАНДА ЗАВЕРШЕНА ===");
            }
        }
        // Добавьте метод для проверки SignalR
        public string GetSignalRState()
        {
            // Вам нужно добавить свойство State в ISignalRService
            // Пока просто для отладки
            return "Unknown";
        }

        [RelayCommand]
        private async Task StopEquipment()
        {
            IsBusy = true;
            try
            {
                await _apiService.StopEquipmentAsync();
                StatusText = "ОСТАНОВКА...";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task EmergencyStop()
        {
            IsBusy = true;
            try
            {
                await _apiService.EmergencyStopAsync();
                StatusText = "АВАРИЙНЫЙ СТОП!";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task Refresh()
        {
            await RefreshDataAsync();
        }

        private async Task RefreshDataAsync()
        {
            IsBusy = true;
            try
            {
                var status = await _apiService.GetStatusAsync();

                App.Current.Dispatcher.Invoke(() =>
                {
                    XPosition = Math.Round(status.XPosition, 2);
                    YPosition = Math.Round(status.YPosition, 2);
                    ZPosition = Math.Round(status.ZPosition, 2);
                    Temperature = Math.Round(status.Temperature, 1);
                    VibrationLevel = Math.Round(status.VibrationLevel, 3);

                    UpdateStatusProperties(status.Status);
                });

                var events = await _apiService.GetEventsAsync(DateTime.UtcNow.AddMinutes(-5));
                App.Current.Dispatcher.Invoke(() =>
                {
                    RecentEvents.Clear();
                    foreach (var ev in events.OrderByDescending(e => e.Timestamp).Take(10))
                    {
                        RecentEvents.Add(ev);
                    }
                });
            }
            catch (Exception ex)
            {
                StatusText = $"ОШИБКА: {ex.Message}";
                StatusColor = "Red";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}