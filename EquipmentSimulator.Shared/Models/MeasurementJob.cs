using EquipmentSimulator.Shared.Enums;

namespace EquipmentSimulator.Shared.Models
{
    public class MeasurementJob
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public JobStatus Status { get; set; } = JobStatus.Pending;

        // Параметры задания
        public List<MeasurementPoint> Points { get; set; } = new();
        public int MeasurementsPerPoint { get; set; } = 5;
        public double MeasurementDelaySeconds { get; set; } = 1.0;

        // Метод для проверки готовности
        public bool IsReadyToStart => Status == JobStatus.Pending && Points.Any();
    }
}