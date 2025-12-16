using EquipmentSimulator.Shared.Events;
using EquipmentSimulator.Shared.Models;
using Microsoft.AspNetCore.SignalR;

namespace EquipmentSimulator.Api.Hubs
{
    public class EquipmentHub : Hub
    {
        // Метод для отправки обновленного статуса оборудования
        public async Task SendStatusUpdate(ProbeStation station)
        {
            await Clients.All.SendAsync("StatusUpdated", station);
        }

        // Метод для отправки нового события
        public async Task SendEvent(EquipmentEvent equipmentEvent)
        {
            await Clients.All.SendAsync("EventAdded", equipmentEvent);
        }

        // Метод для отправки нового результата измерения
        public async Task SendMeasurement(MeasurementResult result)
        {
            await Clients.All.SendAsync("MeasurementAdded", result);
        }

        // ДОБАВЬТЕ ЭТОТ МЕТОД:
        public async Task SendEventToClients(EquipmentEvent equipmentEvent)
        {
            await Clients.All.SendAsync("ReceiveEvent", equipmentEvent);
        }
    }
}

