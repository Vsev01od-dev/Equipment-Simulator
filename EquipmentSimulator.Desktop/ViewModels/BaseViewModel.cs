using CommunityToolkit.Mvvm.ComponentModel;

namespace EquipmentSimulator.Desktop.ViewModels
{
    public class BaseViewModel : ObservableObject
    {
        private bool _isBusy;
        private string _title = string.Empty;
        private string _statusText = string.Empty;
        private string _statusColor = "Gray";

        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public string StatusColor
        {
            get => _statusColor;
            set => SetProperty(ref _statusColor, value);
        }
    }
}
