using ClientApp.Models;
using System.Net.Http;
using System.Net.Http.Json;

namespace ClientApp.Services
{
    public class NewsClient : INewsClient
    {
        private readonly HttpClient _httpClient = new() { BaseAddress = new Uri("https://localhost:7272/") };

        public async Task<GetNewsResultModel?> FetchNews(int page, string search = "")
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<GetNewsResultModel>($"News?page={page}&search={search}");

                return response;
            }
            catch (Exception)
            {
                return new GetNewsResultModel() {NewsList = new List<News>() };
            }
        }

        public async Task<bool> UpdateNews(News news)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync<News>($"News?id={news.Id}", news);

                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
