using EquipmentSimulator.Shared.Enums;

namespace EquipmentSimulator.Shared.Models
{
    public class ProbeStation
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "Зондовая станция Alpha-1";
        public EquipmentStatus Status { get; set; } = EquipmentStatus.Off;
        public double XPosition { get; set; }
        public double YPosition { get; set; }
        public double ZPosition { get; set; }
        public string? CurrentJobId { get; set; }
        public double Temperature { get; set; } = 22.0;
        public double VibrationLevel { get; set; } = 0.01;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        // Метод для обновления времени
        public void UpdateTimestamp() => LastUpdated = DateTime.UtcNow;
    }
}
