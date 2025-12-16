using EquipmentSimulator.Shared.Enums;
using EquipmentSimulator.Shared.Events;
using EquipmentSimulator.Shared.Models;

namespace EquipmentSimulator.Api.Services
{
    public interface IEquipmentService
    {
        // Основные операции со станцией
        ProbeStation GetStatus();
        void Start();
        void Stop();
        void EmergencyStop();
        void MoveTo(double x, double y, double z);

        // Управление заданиями
        MeasurementJob CreateJob(MeasurementJob job);
        IEnumerable<MeasurementJob> GetJobs();
        MeasurementJob? GetJob(string id);
        void StartJob(string jobId);
        void PauseJob();
        void ResumeJob();
        void CancelJob();

        // Работа с результатами
        IEnumerable<MeasurementResult> GetMeasurementResults(string jobId);

        // Работа с событиями
        IEnumerable<EquipmentEvent> GetEvents(DateTime? from = null);
        void AddEvent(string message, EventType type, string source = "System");

        // Симуляция
        void SimulateMeasurementCycle();
    }
}