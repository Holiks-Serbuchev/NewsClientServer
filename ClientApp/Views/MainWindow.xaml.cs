using ClientApp.ViewModels;
using ClientApp.Views;
using System.Threading.Tasks;
using System.Windows;

namespace ClientApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = new MainViewModel();
        }

        private async void NewsList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var viewModel = DataContext as MainViewModel;

            if (viewModel?.SelectedNews == null)
                return;

			var editVm = new EditNewsViewModel(viewModel.SelectedNews);

			var editWindow = new EditNewsWindow
			{
				DataContext = editVm,
				Owner = this
			};

			bool? result = editWindow.ShowDialog();

            if (result != true)
            {
                await viewModel.LoadDataCommand.ExecuteAsync(null);
			}
		}
	}
}