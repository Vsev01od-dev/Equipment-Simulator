namespace EquipmentSimulator.Shared.Events
{
    public class EquipmentEvent
    {
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Message { get; set; } = string.Empty;
        public EventType Type { get; set; }
        public string Source { get; set; } = "System";
    }

    public enum EventType
    {
        Info,
        Warning,
        Error,
        Critical
    }
}