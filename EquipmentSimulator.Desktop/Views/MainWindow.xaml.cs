using EquipmentSimulator.Desktop.ViewModels;
using System.Windows;

namespace EquipmentSimulator.Desktop.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel mainViewModel)
        {
            InitializeComponent();
            DataContext = mainViewModel;
        }
    }
}
