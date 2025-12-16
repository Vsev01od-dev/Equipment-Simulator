using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EquipmentSimulator.Desktop.Services;
using EquipmentSimulator.Shared.Models;
using System.Collections.ObjectModel;

namespace EquipmentSimulator.Desktop.ViewModels
{
    public partial class JobsViewModel : BaseViewModel
    {
        private readonly IApiService _apiService;

        [ObservableProperty]
        private ObservableCollection<MeasurementJob> _jobs = new();

        [ObservableProperty]
        private MeasurementJob? _selectedJob;

        //[ObservableProperty]
        //private string _statusText = "Загрузка...";

        public JobsViewModel(IApiService apiService)
        {
            _apiService = apiService;
            Title = "УПРАВЛЕНИЕ ЗАДАНИЯМИ";
            StatusText = "Загрузка заданий...";

            // Начальная загрузка
            _ = LoadJobsAsync();
        }

        private async Task LoadJobsAsync()
        {
            IsBusy = true;
            StatusText = "Загрузка заданий...";
            try
            {
                var jobs = await _apiService.GetJobsAsync();
                Jobs.Clear();
                foreach (var job in jobs)
                {
                    Jobs.Add(job);
                }
                StatusText = $"Загружено {jobs.Count} заданий";
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task RefreshJobs()
        {
            await LoadJobsAsync();
        }

        [RelayCommand]
        private async Task CreateTestJob()
        {
            IsBusy = true;
            try
            {
                var job = new MeasurementJob
                {
                    Name = $"Тестовое задание {DateTime.Now:HH:mm:ss}",
                    Description = "Автоматически созданное тестовое задание",
                    MeasurementsPerPoint = 3,
                    Points = new List<MeasurementPoint>
                    {
                        new() { X = 10, Y = 10, Z = 5, Label = "Точка A" },
                        new() { X = 20, Y = 20, Z = 5, Label = "Точка B" },
                        new() { X = 30, Y = 30, Z = 5, Label = "Точка C" }
                    }
                };

                var createdJob = await _apiService.CreateJobAsync(job);
                await LoadJobsAsync();
                StatusText = $"Создано задание: {createdJob.Name}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task StartSelectedJob()
        {
            if (SelectedJob != null)
            {
                IsBusy = true;
                try
                {
                    await _apiService.StartJobAsync(SelectedJob.Id);
                    StatusText = $"Задание '{SelectedJob.Name}' запущено";
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }

        [RelayCommand]
        private async Task PauseSelectedJob()
        {
            if (SelectedJob != null)
            {
                IsBusy = true;
                try
                {
                    await _apiService.PauseJobAsync(SelectedJob.Id);
                    StatusText = $"Задание '{SelectedJob.Name}' приостановлено";
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }

        [RelayCommand]
        private async Task ResumeSelectedJob()
        {
            if (SelectedJob != null)
            {
                IsBusy = true;
                try
                {
                    await _apiService.ResumeJobAsync(SelectedJob.Id);
                    StatusText = $"Задание '{SelectedJob.Name}' возобновлено";
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }

        [RelayCommand]
        private async Task CancelSelectedJob()
        {
            if (SelectedJob != null)
            {
                IsBusy = true;
                try
                {
                    await _apiService.CancelJobAsync(SelectedJob.Id);
                    StatusText = $"Задание '{SelectedJob.Name}' отменено";
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }
    }
}