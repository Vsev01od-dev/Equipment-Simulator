using EquipmentSimulator.Shared.Enums;
using EquipmentSimulator.Shared.Events;
using EquipmentSimulator.Shared.Models;
using Microsoft.AspNetCore.SignalR;
using EquipmentSimulator.Api.Hubs;

namespace EquipmentSimulator.Api.Services
{
    public class EquipmentService : IEquipmentService
    {
        private readonly ProbeStation _station;
        private readonly List<MeasurementJob> _jobs;
        private readonly List<MeasurementResult> _results;
        private readonly List<EquipmentEvent> _events;
        private readonly Random _random;
        private readonly IHubContext<EquipmentHub> _hubContext;

        private MeasurementJob? _currentJob;
        private int _currentPointIndex;
        private int _currentMeasurementCount;

        public EquipmentService(IHubContext<EquipmentHub> hubContext)
        {
            _hubContext = hubContext;
            _station = new ProbeStation
            {
                Name = "Виртуальная зондовая станция V1.0",
                Status = EquipmentStatus.Off
            };

            _jobs = new List<MeasurementJob>();
            _results = new List<MeasurementResult>();
            _events = new List<EquipmentEvent>();
            _random = new Random();

            AddEvent("Система инициализирована", EventType.Info, "System");
            AddEvent("Оборудование готово к запуску", EventType.Info, "Equipment");
        }

        // ----------------------
        // Основные операции со станцией
        // ----------------------
        public ProbeStation GetStatus()
        {
            _station.UpdateTimestamp();
            return _station;
        }

        public void Start()
        {
            if (_station.Status == EquipmentStatus.Off)
            {
                _station.Status = EquipmentStatus.Idle;
                AddEvent("Оборудование запущено", EventType.Info, "Operator");

                // ДОБАВЬТЕ ЭТУ СТРОКУ - отправляем обновление через SignalR
                _ = _hubContext.Clients.All.SendAsync("StatusUpdated", _station);
                Console.WriteLine($"EquipmentService: Статус изменен на Idle, отправлено через SignalR");
            }
        }

        public void Stop()
        {
            _station.Status = EquipmentStatus.Off;
            _currentJob = null;
            AddEvent("Оборудование остановлено", EventType.Info, "Operator");

            // ДОБАВЬТЕ ЭТУ СТРОКУ
            _ = _hubContext.Clients.All.SendAsync("StatusUpdated", _station);
            Console.WriteLine($"EquipmentService: Статус изменен на Off, отправлено через SignalR");
        }

        public void EmergencyStop()
        {
            _station.Status = EquipmentStatus.EmergencyStop;
            AddEvent("АВАРИЙНАЯ ОСТАНОВКА!", EventType.Critical, "SafetySystem");

            // ДОБАВЬТЕ ЭТУ СТРОКУ
            _ = _hubContext.Clients.All.SendAsync("StatusUpdated", _station);
            Console.WriteLine($"EquipmentService: Статус изменен на EmergencyStop, отправлено через SignalR");
        }

        public void MoveTo(double x, double y, double z)
        {
            if (_station.Status == EquipmentStatus.Idle || _station.Status == EquipmentStatus.Running)
            {
                _station.XPosition = x;
                _station.YPosition = y;
                _station.ZPosition = z;
                AddEvent($"Перемещение в точку ({x:F2}, {y:F2}, {z:F2})", EventType.Info, "MotionController");
            }
        }

        // ----------------------
        // Управление заданиями
        // ----------------------
        public MeasurementJob CreateJob(MeasurementJob job)
        {
            _jobs.Add(job);
            AddEvent($"Создано задание: {job.Name} (точек: {job.Points.Count})", EventType.Info, "Scheduler");
            return job;
        }

        public IEnumerable<MeasurementJob> GetJobs() => _jobs;

        public MeasurementJob? GetJob(string id) => _jobs.FirstOrDefault(j => j.Id == id);

        public void StartJob(string jobId)
        {
            var job = GetJob(jobId);
            if (job != null && _station.Status == EquipmentStatus.Idle && job.IsReadyToStart)
            {
                _station.Status = EquipmentStatus.Running;
                _station.CurrentJobId = jobId;
                _currentJob = job;
                _currentPointIndex = 0;
                _currentMeasurementCount = 0;

                job.Status = JobStatus.Running;
                job.StartedAt = DateTime.UtcNow;

                AddEvent($"Запущено выполнение задания: {job.Name}", EventType.Info, "Scheduler");

                // ДОБАВЬТЕ ЭТУ СТРОКУ
                _ = _hubContext.Clients.All.SendAsync("StatusUpdated", _station);
                Console.WriteLine($"EquipmentService: Статус изменен на Running (задание {jobId}), отправлено через SignalR");
            }
        }

        public void PauseJob()
        {
            if (_currentJob != null && _station.Status == EquipmentStatus.Running)
            {
                _station.Status = EquipmentStatus.Paused;
                _currentJob.Status = JobStatus.Paused;
                AddEvent("Выполнение задания приостановлено", EventType.Info, "Operator");

                // ДОБАВЬТЕ ЭТУ СТРОКУ
                _ = _hubContext.Clients.All.SendAsync("StatusUpdated", _station);
                Console.WriteLine($"EquipmentService: Статус изменен на Paused, отправлено через SignalR");
            }
        }

        public void ResumeJob()
        {
            if (_currentJob != null && _station.Status == EquipmentStatus.Paused)
            {
                _station.Status = EquipmentStatus.Running;
                _currentJob.Status = JobStatus.Running;
                AddEvent("Выполнение задания возобновлено", EventType.Info, "Operator");

                // ДОБАВЬТЕ ЭТУ СТРОКУ
                _ = _hubContext.Clients.All.SendAsync("StatusUpdated", _station);
                Console.WriteLine($"EquipmentService: Статус изменен на Running, отправлено через SignalR");
            }
        }

        public void CancelJob()
        {
            if (_currentJob != null)
            {
                _station.Status = EquipmentStatus.Idle;
                _station.CurrentJobId = null;
                _currentJob.Status = JobStatus.Cancelled;
                _currentJob.CompletedAt = DateTime.UtcNow;
                AddEvent("Выполнение задания отменено", EventType.Warning, "Operator");

                // ДОБАВЬТЕ ЭТУ СТРОКУ
                _ = _hubContext.Clients.All.SendAsync("StatusUpdated", _station);
                Console.WriteLine($"EquipmentService: Статус изменен на Idle (отмена задания), отправлено через SignalR");

                _currentJob = null;
            }
        }

        // ----------------------
        // Работа с результатами и событиями
        // ----------------------
        public IEnumerable<MeasurementResult> GetMeasurementResults(string jobId)
        {
            return _results.Where(r => r.JobId == jobId);
        }

        public IEnumerable<EquipmentEvent> GetEvents(DateTime? from = null)
        {
            return from.HasValue
                ? _events.Where(e => e.Timestamp >= from.Value).OrderByDescending(e => e.Timestamp)
                : _events.OrderByDescending(e => e.Timestamp);
        }

        public void AddEvent(string message, EventType type, string source = "System")
        {
            var equipmentEvent = new EquipmentEvent
            {
                Timestamp = DateTime.UtcNow,
                Message = message,
                Type = type,
                Source = source
            };

            _events.Add(equipmentEvent);

            // Ограничиваем количество хранимых событий
            if (_events.Count > 1000)
                _events.RemoveRange(0, 100);

            // Отправляем событие всем клиентам SignalR
            _hubContext.Clients.All.SendAsync("EventAdded", equipmentEvent);
        }

        // ----------------------
        // Симуляция измерений
        // ----------------------
        public void SimulateMeasurementCycle()
        {
            if (_station.Status != EquipmentStatus.Running || _currentJob == null)
                return;

            try
            {
                var currentPoint = _currentJob.Points[_currentPointIndex];

                _station.XPosition = currentPoint.X;
                _station.YPosition = currentPoint.Y;
                _station.ZPosition = currentPoint.Z;

                var measurement = new MeasurementResult
                {
                    JobId = _currentJob.Id,
                    PointId = currentPoint.Id,
                    X = currentPoint.X,
                    Y = currentPoint.Y,
                    Z = currentPoint.Z,
                    Temperature = _station.Temperature,
                    Vibration = _station.VibrationLevel,
                    Value = GenerateMeasurementValue(currentPoint),
                    IsValid = _random.NextDouble() > 0.05
                };

                _results.Add(measurement);
                _currentMeasurementCount++;

                AddEvent($"Измерение точки {currentPoint.Label}: {measurement.Value:F3} В",
                         measurement.IsValid ? EventType.Info : EventType.Warning,
                         "ProbeSystem");

                if (_currentMeasurementCount >= _currentJob.MeasurementsPerPoint)
                {
                    _currentMeasurementCount = 0;
                    _currentPointIndex++;

                    if (_currentPointIndex >= _currentJob.Points.Count)
                        CompleteJob();
                }

                SimulateParameters();
            }
            catch (Exception ex)
            {
                AddEvent($"Ошибка при измерении: {ex.Message}", EventType.Error, "ProbeSystem");
            }
        }

        private void CompleteJob()
        {
            _station.Status = EquipmentStatus.Idle;
            _station.CurrentJobId = null;

            if (_currentJob != null)
            {
                _currentJob.Status = JobStatus.Completed;
                _currentJob.CompletedAt = DateTime.UtcNow;
                AddEvent($"Задание '{_currentJob.Name}' успешно выполнено", EventType.Info, "Scheduler");

                // ДОБАВЬТЕ ЭТУ СТРОКУ
                _ = _hubContext.Clients.All.SendAsync("StatusUpdated", _station);
                Console.WriteLine($"EquipmentService: Задание завершено, статус изменен на Idle, отправлено через SignalR");

                _currentJob = null;
            }
        }

        private double GenerateMeasurementValue(MeasurementPoint point)
        {
            double baseValue = 1.2 + (point.X + point.Y) * 0.001;
            double noise = (_random.NextDouble() - 0.5) * 0.1;
            return baseValue + noise;
        }

        private void SimulateParameters()
        {
            _station.Temperature += (_random.NextDouble() - 0.5) * 0.2;
            _station.Temperature = Math.Clamp(_station.Temperature, 20.0, 30.0);

            _station.VibrationLevel = 0.01 + _random.NextDouble() * 0.04;

            _station.UpdateTimestamp();
        }
    }
}
