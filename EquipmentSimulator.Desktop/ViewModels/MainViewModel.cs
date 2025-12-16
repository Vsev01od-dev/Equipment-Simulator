using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace EquipmentSimulator.Desktop.ViewModels
{
    public partial class MainViewModel : BaseViewModel
    {
        [ObservableProperty]
        private BaseViewModel _currentViewModel;

        [ObservableProperty]
        private EquipmentViewModel _equipmentViewModel;

        [ObservableProperty]
        private JobsViewModel _jobsViewModel;

        public MainViewModel(EquipmentViewModel equipmentViewModel, JobsViewModel jobsViewModel)
        {
            _equipmentViewModel = equipmentViewModel;
            _jobsViewModel = jobsViewModel;
            _currentViewModel = equipmentViewModel;

            Title = "Виртуальная зондовая станция";
        }

        [RelayCommand]
        private void ShowEquipmentView()
        {
            CurrentViewModel = EquipmentViewModel;
        }

        [RelayCommand]
        private void ShowJobsView()
        {
            CurrentViewModel = JobsViewModel;
        }
    }
}
