using EquipmentSimulator.Shared.Events;
using EquipmentSimulator.Shared.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace EquipmentSimulator.Desktop.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly string _baseUrl;

        public ApiService(string baseUrl = null)
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

            _httpClient = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(30)
            };

            _baseUrl = baseUrl ?? "https://localhost:7226";

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public async Task<ProbeStation> GetStatusAsync()
        {
            return await HandleRequestAsync<ProbeStation>(() =>
                _httpClient.GetAsync($"{_baseUrl}/api/Equipment/status"));
        }

        public async Task StartEquipmentAsync()
        {
            System.Diagnostics.Debug.WriteLine("ApiService: Отправляю POST запрос на /api/Equipment/start");

            try
            {
                var response = await _httpClient.PostAsync($"{_baseUrl}/api/Equipment/start", null);
                System.Diagnostics.Debug.WriteLine($"ApiService: Ответ получен: {response.StatusCode}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ApiService: Ошибка: {ex.Message}");
                throw;
            }
        }

        public async Task StopEquipmentAsync()
        {
            await HandleRequestAsync(() =>
                _httpClient.PostAsync($"{_baseUrl}/api/Equipment/stop", null));
        }

        public async Task EmergencyStopAsync()
        {
            await HandleRequestAsync(() =>
                _httpClient.PostAsync($"{_baseUrl}/api/Equipment/emergencyStop", null));
        }

        public async Task MoveToAsync(double x, double y, double z)
        {
            var request = new { X = x, Y = y, Z = z };
            await HandleRequestAsync(() =>
                _httpClient.PostAsJsonAsync($"{_baseUrl}/api/Equipment/move", request));
        }

        public async Task<List<MeasurementJob>> GetJobsAsync()
        {
            return await HandleRequestAsync<List<MeasurementJob>>(() =>
                _httpClient.GetAsync($"{_baseUrl}/api/Equipment/jobs"));
        }

        public async Task<MeasurementJob> CreateJobAsync(MeasurementJob job)
        {
            return await HandleRequestAsync<MeasurementJob>(() =>
                _httpClient.PostAsJsonAsync($"{_baseUrl}/api/Equipment/jobs", job));
        }

        public async Task StartJobAsync(string jobId)
        {
            await HandleRequestAsync(() =>
                _httpClient.PostAsync($"{_baseUrl}/api/Equipment/jobs/{jobId}/start", null));
        }

        public async Task PauseJobAsync(string jobId)
        {
            await HandleRequestAsync(() =>
                _httpClient.PostAsync($"{_baseUrl}/api/Equipment/jobs/{jobId}/pause", null));
        }

        public async Task ResumeJobAsync(string jobId)
        {
            await HandleRequestAsync(() =>
                _httpClient.PostAsync($"{_baseUrl}/api/Equipment/jobs/{jobId}/resume", null));
        }

        public async Task CancelJobAsync(string jobId)
        {
            await HandleRequestAsync(() =>
                _httpClient.PostAsync($"{_baseUrl}/api/Equipment/jobs/{jobId}/cancel", null));
        }

        public async Task<List<MeasurementResult>> GetJobResultsAsync(string jobId)
        {
            return await HandleRequestAsync<List<MeasurementResult>>(() =>
                _httpClient.GetAsync($"{_baseUrl}/api/Equipment/jobs/{jobId}/results"));
        }

        public async Task<List<EquipmentEvent>> GetEventsAsync(DateTime? from = null)
        {
            var url = $"{_baseUrl}/api/Equipment/events";
            if (from.HasValue)
                url += $"?from={from.Value:O}";

            return await HandleRequestAsync<List<EquipmentEvent>>(() =>
                _httpClient.GetAsync(url));
        }

        // Вспомогательные методы для обработки ошибок
        private async Task<T> HandleRequestAsync<T>(Func<Task<HttpResponseMessage>> request)
        {
            try
            {
                var response = await request();
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Ошибка сети: {ex.Message}", ex);
            }
            catch (TaskCanceledException)
            {
                throw new Exception("Таймаут запроса (30 секунд)");
            }
        }

        private async Task HandleRequestAsync(Func<Task<HttpResponseMessage>> request)
        {
            try
            {
                var response = await request();
                response.EnsureSuccessStatusCode();
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Ошибка сети: {ex.Message}", ex);
            }
            catch (TaskCanceledException)
            {
                throw new Exception("Таймаут запроса (30 секунд)");
            }
        }
    }
}