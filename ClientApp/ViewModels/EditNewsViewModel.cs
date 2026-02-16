using ClientApp.Models;
using ClientApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;

namespace ClientApp.ViewModels
{
    public partial class EditNewsViewModel : ObservableObject
    {
        private readonly News _originalNews;
        private readonly INewsClient _client;
        [ObservableProperty]
        private string _headerText;
        public EditNewsViewModel(News originalNews)
        {
            _originalNews = originalNews;
            _headerText = _originalNews.Header;
            _client = new NewsClient();
        }

        [RelayCommand]
        private async Task SaveNews()
        {
            var updatedNews = new News()
            {
                Id = _originalNews.Id,
                Header = HeaderText,
                Date = DateTime.Now,
                Important = _originalNews.Important,
            };

            var result = await _client.UpdateNews(updatedNews);

            if (result)
                MessageBox.Show("The data has been updated successfully.", "Information",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            else
                MessageBox.Show("Something went wrong.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);


        }
    }
}
