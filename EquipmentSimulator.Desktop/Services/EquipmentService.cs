using CommunityToolkit.Mvvm.Messaging;
using EquipmentSimulator.Desktop.Messages;
using EquipmentSimulator.Shared.Enums;

using EquipmentSimulator.Shared.Events;
using EquipmentSimulator.Shared.Models;
using System.Timers;

namespace EquipmentSimulator.Desktop.Services
{
    public class EquipmentService : IEquipmentService
    {
        private readonly IApiService _apiService;
        private readonly SignalRService _signalRService; // <-- добавлено
        private readonly System.Timers.Timer _refreshTimer;

        public ProbeStation CurrentStatus { get; private set; }
        public List<MeasurementJob> Jobs { get; private set; } = new();
        public List<EquipmentEvent> Events { get; private set; } = new();

        public event Action StatusChanged;
        public event Action JobsChanged;
        public event Action EventsChanged;

        public EquipmentService(IApiService apiService, SignalRService signalRService)
        {
            _apiService = apiService;
            _signalRService = signalRService;

            CurrentStatus = new ProbeStation
            {
                Status = EquipmentStatus.Off
            };

            // Таймер для fallback обновления
            _refreshTimer = new System.Timers.Timer(3000);
            _refreshTimer.Elapsed += async (s, e) => await RefreshAllAsync();

            // Подписываемся на события SignalR
            _signalRService.StatusUpdated += OnStatusUpdated;
            _signalRService.EventAdded += OnEventAdded;
            _signalRService.MeasurementAdded += OnMeasurementAdded;
        }

        public async Task InitializeAsync()
        {
            await _signalRService.ConnectAsync(); // подключаемся к SignalR
            await RefreshAllAsync();
            _refreshTimer.Start();
        }

        private async Task RefreshAllAsync()
        {
            await RefreshStatusAsync();
            await RefreshJobsAsync();
            await RefreshEventsAsync();
        }

        #region Refresh Methods
        public async Task RefreshStatusAsync()
        {
            try
            {
                var status = await _apiService.GetStatusAsync();
                CurrentStatus = status;
                StatusChanged?.Invoke();
                WeakReferenceMessenger.Default.Send(new StatusUpdatedMessage(status));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error refreshing status: {ex.Message}");
            }
        }

        public async Task RefreshJobsAsync()
        {
            try
            {
                var jobs = await _apiService.GetJobsAsync();
                Jobs = jobs;
                JobsChanged?.Invoke();
                WeakReferenceMessenger.Default.Send(new JobsUpdatedMessage(jobs));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error refreshing jobs: {ex.Message}");
            }
        }

        public async Task RefreshEventsAsync()
        {
            try
            {
                var events = await _apiService.GetEventsAsync(DateTime.UtcNow.AddMinutes(-5));
                Events = events;
                EventsChanged?.Invoke();
                WeakReferenceMessenger.Default.Send(new EventsUpdatedMessage(events));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error refreshing events: {ex.Message}");
            }
        }
        #endregion

        #region SignalR Handlers
        private void OnStatusUpdated(ProbeStation station)
        {
            CurrentStatus = station;
            StatusChanged?.Invoke();
            WeakReferenceMessenger.Default.Send(new StatusUpdatedMessage(station));
        }

        private void OnEventAdded(EquipmentEvent equipmentEvent)
        {
            Events.Insert(0, equipmentEvent); // новые события сверху
            EventsChanged?.Invoke();
            WeakReferenceMessenger.Default.Send(new EventsUpdatedMessage(Events));
        }

        private void OnMeasurementAdded(MeasurementResult measurement)
        {
            var job = Jobs.FirstOrDefault(j => j.Id == measurement.JobId);
            if (job != null)
            {
                // Можно добавить сюда обновление графиков
            }
        }
        #endregion
    }
}



/*
using CommunityToolkit.Mvvm.Messaging;
using EquipmentSimulator.Desktop.Messages;
using EquipmentSimulator.Shared.Enums;
using EquipmentSimulator.Shared.Events;
using EquipmentSimulator.Shared.Models;
using System.Timers;

namespace EquipmentSimulator.Desktop.Services
{
    /// <summary>
    /// Central application state holder (Single Source of Truth).
    /// Receives data from API and SignalR, updates state, notifies UI.
    /// </summary>
    public sealed class EquipmentService : IEquipmentService, IDisposable
    {
        private readonly IApiService _apiService;
        private readonly SignalRService _signalRService;
        private readonly System.Timers.Timer _refreshTimer;

        private bool _isRefreshing;

        // =========================
        // STATE (Single Source)
        // =========================

        public ProbeStation CurrentStatus { get; private set; } =
            new() { Status = EquipmentStatus.Off };

        public IReadOnlyList<MeasurementJob> Jobs => _jobs;
        public IReadOnlyList<EquipmentEvent> Events => _events;

        private readonly List<MeasurementJob> _jobs = new();
        private readonly List<EquipmentEvent> _events = new();

        // =========================
        // LIFECYCLE
        // =========================

        public EquipmentService(
            IApiService apiService,
            SignalRService signalRService)
        {
            _apiService = apiService;
            _signalRService = signalRService;

            // Timer = fallback ONLY
            _refreshTimer = new System.Timers.Timer(5000);
            _refreshTimer.Elapsed += async (_, _) => await RefreshFallbackAsync();

            // SignalR subscriptions (single connection)
            _signalRService.StatusUpdated += HandleStatusUpdated;
            _signalRService.EventAdded += HandleEventAdded;
            _signalRService.MeasurementAdded += HandleMeasurementAdded;
        }

        public async Task InitializeAsync()
        {
            await _signalRService.ConnectAsync();
            await RefreshFallbackAsync();
            _refreshTimer.Start();
        }

        // =========================
        // FALLBACK (API)
        // =========================

        private async Task RefreshFallbackAsync()
        {
            if (_isRefreshing)
                return;

            try
            {
                _isRefreshing = true;

                await RefreshStatusAsync();
                await RefreshJobsAsync();
                await RefreshEventsAsync();
            }
            catch
            {
                // Логгер добавим позже, сейчас не распыляемся
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private async Task RefreshStatusAsync()
        {
            var status = await _apiService.GetStatusAsync();
            UpdateStatus(status);
        }

        private async Task RefreshJobsAsync()
        {
            var jobs = await _apiService.GetJobsAsync();
            _jobs.Clear();
            _jobs.AddRange(jobs);

            WeakReferenceMessenger.Default.Send(
                new JobsUpdatedMessage(_jobs));
        }

        private async Task RefreshEventsAsync()
        {
            var events = await _apiService.GetEventsAsync(
                DateTime.UtcNow.AddMinutes(-10));

            _events.Clear();
            _events.AddRange(events.OrderByDescending(e => e.Timestamp));

            WeakReferenceMessenger.Default.Send(
                new EventsUpdatedMessage(_events));
        }

        // =========================
        // SIGNALR HANDLERS
        // =========================

        private void HandleStatusUpdated(ProbeStation station)
        {
            UpdateStatus(station);
        }

        private void HandleEventAdded(EquipmentEvent equipmentEvent)
        {
            _events.Insert(0, equipmentEvent);

            if (_events.Count > 500)
                _events.RemoveRange(500, _events.Count - 500);

            WeakReferenceMessenger.Default.Send(
                new EventsUpdatedMessage(_events));
        }

        private void HandleMeasurementAdded(MeasurementResult measurement)
        {
            // Пока MeasurementResult не часть глобального состояния
            // Графики будут подписываться напрямую
        }

        // =========================
        // INTERNAL STATE UPDATE
        // =========================

        private void UpdateStatus(ProbeStation station)
        {
            CurrentStatus = station;

            WeakReferenceMessenger.Default.Send(
                new StatusUpdatedMessage(station));
        }

        // =========================
        // CLEANUP
        // =========================

        public void Dispose()
        {
            _refreshTimer.Stop();
            _refreshTimer.Dispose();

            _signalRService.StatusUpdated -= HandleStatusUpdated;
            _signalRService.EventAdded -= HandleEventAdded;
            _signalRService.MeasurementAdded -= HandleMeasurementAdded;
        }
    }
}

*/