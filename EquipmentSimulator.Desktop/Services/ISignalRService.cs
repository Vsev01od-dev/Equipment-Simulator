using EquipmentSimulator.Shared.Events;
using EquipmentSimulator.Shared.Models;
using System;
using System.Threading.Tasks;

namespace EquipmentSimulator.Desktop.Services
{
    public interface ISignalRService
    {
        event Action<ProbeStation> StatusUpdated;
        event Action<EquipmentEvent> EventAdded;
        event Action<MeasurementResult> MeasurementAdded;

        Task ConnectAsync();
        Task DisconnectAsync();
    }
}

