using Server.Data;
using Server.Models;
using Server.Repository;

namespace Server.Services
{
    public class NewsService : INewsService
    {
        private readonly INewsRepository _newsRepository;
        public NewsService(INewsRepository newsRepository)
        {
            _newsRepository = newsRepository;
        }

        public async Task<GetNewsResultModel> GetNews(int page, string search = "")
        {
            page = page < 1 ? 1 : page;

            var result = await _newsRepository.GetNews(page, search);

            return result;
        }

		public async Task<bool> UpdateNews(int id, News updatedNews)
		{
            if (updatedNews == null)
                return false;

            var result = await _newsRepository.UpdateNews(id, updatedNews);

            return result;
		}
	}
}
