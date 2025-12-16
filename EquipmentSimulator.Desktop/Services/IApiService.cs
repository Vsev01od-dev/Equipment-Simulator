using EquipmentSimulator.Shared.Events;
using EquipmentSimulator.Shared.Models;

namespace EquipmentSimulator.Desktop.Services
{
    public interface IApiService
    {
        Task<ProbeStation> GetStatusAsync();
        Task StartEquipmentAsync();
        Task StopEquipmentAsync();
        Task EmergencyStopAsync();
        Task MoveToAsync(double x, double y, double z);
        Task<List<MeasurementJob>> GetJobsAsync();
        Task<MeasurementJob> CreateJobAsync(MeasurementJob job);
        Task StartJobAsync(string jobId);

        // ИЗМЕНИТЬ: добавить параметр jobId
        Task PauseJobAsync(string jobId);
        Task ResumeJobAsync(string jobId);
        Task CancelJobAsync(string jobId);

        Task<List<MeasurementResult>> GetJobResultsAsync(string jobId);
        Task<List<EquipmentEvent>> GetEventsAsync(DateTime? from = null);
    }
}