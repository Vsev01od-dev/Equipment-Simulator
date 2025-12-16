using Microsoft.AspNetCore.SignalR;
using EquipmentSimulator.Api.Hubs;

namespace EquipmentSimulator.Api.Services
{
    public class EquipmentBackgroundService : BackgroundService
    {
        private readonly IEquipmentService _equipmentService;
        private readonly ILogger<EquipmentBackgroundService> _logger;
        private readonly PeriodicTimer _timer = new(TimeSpan.FromSeconds(1));

        public EquipmentBackgroundService(
            IEquipmentService equipmentService,
            ILogger<EquipmentBackgroundService> logger)
        {
            _equipmentService = equipmentService;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Equipment Background Service started.");

            while (await _timer.WaitForNextTickAsync(stoppingToken) && !stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _equipmentService.SimulateMeasurementCycle();

                    // Периодически отправляем статус даже без изменений
                    var status = _equipmentService.GetStatus();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in equipment simulation cycle");
                }
            }

            _logger.LogInformation("Equipment Background Service stopped.");
        }
    }
}