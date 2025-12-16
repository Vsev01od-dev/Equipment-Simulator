using Microsoft.AspNetCore.SignalR.Client;
using EquipmentSimulator.Shared.Events;
using EquipmentSimulator.Shared.Models;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace EquipmentSimulator.Desktop.Services
{
    public class SignalRService : ISignalRService
    {
        private HubConnection _connection;
        private readonly string _hubUrl = "https://localhost:7226/equipmentHub"; // HTTPS, но SSL ошибки игнорируются

        public event Action<ProbeStation> StatusUpdated;
        public event Action<EquipmentEvent> EventAdded;
        public event Action<MeasurementResult> MeasurementAdded;

        public SignalRService()
        {
            _connection = new HubConnectionBuilder()
                .WithUrl(_hubUrl, options =>
                {
                    options.HttpMessageHandlerFactory = (message) =>
                    {
                        if (message is HttpClientHandler clientHandler)
                        {
                            // Игнорируем ошибки SSL сертификата для локальной разработки
                            clientHandler.ServerCertificateCustomValidationCallback +=
                                (sender, cert, chain, sslPolicyErrors) => true;
                        }
                        return message;
                    };
                })
                .WithAutomaticReconnect()
                .Build();

            RegisterHandlers();
        }

        private void RegisterHandlers()
        {
            _connection.On<ProbeStation>("StatusUpdated", station =>
            {
                Console.WriteLine($"SignalR: Получен StatusUpdated - {station.Status}");
                StatusUpdated?.Invoke(station);
            });

            _connection.On<EquipmentEvent>("EventAdded", evt =>
            {
                Console.WriteLine($"SignalR: Получен EventAdded - {evt.Message}");
                EventAdded?.Invoke(evt);
            });

            _connection.On<MeasurementResult>("MeasurementAdded", res =>
            {
                Console.WriteLine($"SignalR: Получен MeasurementAdded - {res.Value}");
                MeasurementAdded?.Invoke(res);
            });
        }

        public async Task ConnectAsync()
        {
            if (_connection.State == HubConnectionState.Disconnected)
            {
                try
                {
                    await _connection.StartAsync();
                    Console.WriteLine($"SignalR подключен к {_hubUrl}");
                    Console.WriteLine($"SignalR Connection ID: {_connection.ConnectionId}");
                    Console.WriteLine($"SignalR State: {_connection.State}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка подключения SignalR: {ex.Message}");
                    Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                }
            }
        }

        // Добавьте свойство для проверки состояния
        public string GetConnectionState()
        {
            return _connection.State.ToString();
        }

        public async Task DisconnectAsync()
        {
            if (_connection.State != HubConnectionState.Disconnected)
            {
                await _connection.StopAsync();
                Console.WriteLine("SignalR disconnected");
            }
        }
    }
}


/*
using Microsoft.AspNetCore.SignalR.Client;
using EquipmentSimulator.Shared.Events;
using EquipmentSimulator.Shared.Models;

namespace EquipmentSimulator.Desktop.Services
{
    /// <summary>
    /// Pure SignalR transport service.
    /// No state. No business logic.
    /// </summary>
    public sealed class SignalRService : ISignalRService, IDisposable
    {
        private readonly HubConnection _connection;
        private bool _isConnected;

        public event Action<ProbeStation>? StatusUpdated;
        public event Action<EquipmentEvent>? EventAdded;
        public event Action<MeasurementResult>? MeasurementAdded;

        public SignalRService()
        {
            var hubUrl = "https://localhost:7226/equipmentHub";

            _connection = new HubConnectionBuilder()
                .WithUrl(hubUrl)
                .WithAutomaticReconnect()
                .Build();

            RegisterHandlers();
        }

        private void RegisterHandlers()
        {
            _connection.On<ProbeStation>("StatusUpdated",
                station => StatusUpdated?.Invoke(station));

            _connection.On<EquipmentEvent>("EventAdded",
                evt => EventAdded?.Invoke(evt));

            _connection.On<MeasurementResult>("MeasurementAdded",
                result => MeasurementAdded?.Invoke(result));
        }

        public async Task ConnectAsync()
        {
            if (_isConnected)
                return;

            await _connection.StartAsync();
            _isConnected = true;
        }

        public async Task DisconnectAsync()
        {
            if (!_isConnected)
                return;

            await _connection.StopAsync();
            _isConnected = false;
        }

        public void Dispose()
        {
            _connection.StopAsync().Wait();
            _connection.DisposeAsync().AsTask().Wait();
        }
    }
}
*/