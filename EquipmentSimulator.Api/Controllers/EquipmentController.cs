using EquipmentSimulator.Api.Services;
using EquipmentSimulator.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentSimulator.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipmentController : ControllerBase
    {
        private readonly IEquipmentService _equipmentService;
        private readonly ILogger<EquipmentController> _logger;

        public EquipmentController(
            IEquipmentService equipmentService,
            ILogger<EquipmentController> logger)
        {
            _equipmentService = equipmentService;
            _logger = logger;
        }

        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            _logger.LogInformation("Getting equipment status");
            return Ok(_equipmentService.GetStatus());
        }

        [HttpPost("start")]
        public IActionResult Start()
        {
            _equipmentService.Start();
            _logger.LogInformation("Equipment started");
            return Ok(new { Message = "Equipment started" });
        }

        [HttpPost("stop")]
        public IActionResult Stop()
        {
            _equipmentService.Stop();
            _logger.LogInformation("Equipment stopped");
            return Ok(new { Message = "Equipment stopped" });
        }

        [HttpPost("emergencyStop")]
        public IActionResult EmergencyStop()
        {
            _equipmentService.EmergencyStop();
            _logger.LogInformation("Emergency stop activated");
            return Ok(new { Message = "Emergency stop activated" });
        }

        [HttpPost("move")]
        public IActionResult Move([FromBody] MoveRequest request)
        {
            _equipmentService.MoveTo(request.X, request.Y, request.Z);
            _logger.LogInformation($"Moving to ({request.X}, {request.Y}, {request.Z})");
            return Ok(new { Message = $"Moving to ({request.X}, {request.Y}, {request.Z})" });
        }

        [HttpGet("jobs")]
        public IActionResult GetJobs()
        {
            return Ok(_equipmentService.GetJobs());
        }

        [HttpPost("jobs")]
        public IActionResult CreateJob([FromBody] MeasurementJob job)
        {
            var createdJob = _equipmentService.CreateJob(job);
            return CreatedAtAction(nameof(GetJob), new { id = createdJob.Id }, createdJob);
        }

        [HttpGet("jobs/{id}")]
        public IActionResult GetJob(string id)
        {
            var job = _equipmentService.GetJob(id);
            if (job == null) return NotFound();
            return Ok(job);
        }

        [HttpPost("jobs/{id}/start")]
        public IActionResult StartJob(string id)
        {
            _equipmentService.StartJob(id);
            return Ok(new { Message = $"Job {id} started" });
        }

        [HttpPost("jobs/{id}/pause")]
        public IActionResult PauseJob(string id)
        {
            _equipmentService.PauseJob();
            return Ok(new { Message = $"Job {id} paused" });
        }

        [HttpPost("jobs/{id}/resume")]
        public IActionResult ResumeJob(string id)
        {
            _equipmentService.ResumeJob();
            return Ok(new { Message = $"Job {id} resumed" });
        }

        [HttpPost("jobs/{id}/cancel")]
        public IActionResult CancelJob(string id)
        {
            _equipmentService.CancelJob();
            return Ok(new { Message = $"Job {id} cancelled" });
        }

        [HttpGet("jobs/{id}/results")]
        public IActionResult GetJobResults(string id)
        {
            var results = _equipmentService.GetMeasurementResults(id);
            return Ok(results);
        }

        [HttpGet("events")]
        public IActionResult GetEvents([FromQuery] DateTime? from = null)
        {
            return Ok(_equipmentService.GetEvents(from));
        }
    }

    public class MoveRequest
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
    }
}