using EquipmentSimulator.Shared.Enums;
using EquipmentSimulator.Shared.Events;
using EquipmentSimulator.Shared.Models;

namespace EquipmentSimulator.Desktop.Services
{
    public interface IEquipmentService
    {
        ProbeStation CurrentStatus { get; }
        List<MeasurementJob> Jobs { get; }
        List<EquipmentEvent> Events { get; }

        event Action StatusChanged;
        event Action JobsChanged;
        event Action EventsChanged;

        Task InitializeAsync();
        Task RefreshStatusAsync();
        Task RefreshJobsAsync();
        Task RefreshEventsAsync();
    }
}


/*
using EquipmentSimulator.Shared.Events;
using EquipmentSimulator.Shared.Models;

namespace EquipmentSimulator.Desktop.Services
{
    public interface IEquipmentService
    {
        ProbeStation CurrentStatus { get; }

        IReadOnlyList<MeasurementJob> Jobs { get; }
        IReadOnlyList<EquipmentEvent> Events { get; }

        Task InitializeAsync();
    }
}

*/

