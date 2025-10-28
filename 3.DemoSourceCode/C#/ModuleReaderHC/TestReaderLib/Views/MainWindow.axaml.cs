using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using RFID_MoudleReader.ViewModels;

namespace RFID_MoudleReader.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}

