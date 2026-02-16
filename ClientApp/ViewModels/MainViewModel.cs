using ClientApp.Models;
using ClientApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace ClientApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly INewsClient _client;
        [ObservableProperty]
        private ObservableCollection<News> _newsList = new();
        [ObservableProperty]
        private string _searchText = string.Empty;
        [ObservableProperty]
        private int _currentPage = 1;
        [ObservableProperty]
        private News? selectedNews;
        [ObservableProperty]
        private string _pageInfo = "1/1";
		private readonly int _itemsOnPageCount = 10;
        private int _totalPageCount = 0;

        public MainViewModel()
        {
            _client = new NewsClient();

            LoadDataCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadData()
        {
            var items = await _client.FetchNews(CurrentPage, SearchText);

            NewsList.Clear();

            foreach (var item in items.NewsList)
                NewsList.Add(item);

            _totalPageCount = CalculatePageCount(items.Total);

            CurrentPage = _totalPageCount != 0 ? CurrentPage : 0;

            PageInfo = $"{CurrentPage}/{_totalPageCount}";
        }

        [RelayCommand]
        private async Task NextPage()
        {
            CurrentPage = CurrentPage + 1 >= _totalPageCount ? _totalPageCount : CurrentPage + 1;

            await LoadDataCommand.ExecuteAsync(null);
        }

        [RelayCommand]
        private async Task PreviousPage()
        {
            CurrentPage = CurrentPage - 1 <= 1 ? 1 : CurrentPage - 1;

            await LoadDataCommand.ExecuteAsync(null);
        }

        partial void OnSearchTextChanged(string value)
        {
            _currentPage = 1;

            LoadDataCommand.ExecuteAsync(null);
        }

        private int CalculatePageCount(int itemCount)
        {
            decimal totalPageCount = Math.Ceiling((decimal)itemCount / (decimal)_itemsOnPageCount);

            return Convert.ToInt32(totalPageCount);
        }
    }
}
