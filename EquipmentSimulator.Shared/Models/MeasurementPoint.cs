namespace EquipmentSimulator.Shared.Models
{
    public class MeasurementPoint
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public string Label { get; set; } = string.Empty;
    }
}
