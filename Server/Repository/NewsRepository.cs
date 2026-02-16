using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.Models;

namespace Server.Repository
{
    public class NewsRepository : INewsRepository
    {
        private readonly AppDBContext _dbContext;
        private readonly int _pageSize = 10;

        public NewsRepository(AppDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<GetNewsResultModel> GetNews(int page, string search = "")
        {
			var query = _dbContext.News.Select(x => new News
			{
				Id = x.Id,
				Header = x.Header ?? "Без заголовка",
				Date = !string.IsNullOrEmpty(x.Date.ToString()) ? x.Date : DateTime.MinValue,
				Important = x.Important
			}).OrderByDescending(i => i.Important);

			var results = new List<News>();
            int total = 0;

            if (string.IsNullOrEmpty(search))
            {
                results = await query.Skip((page - 1) * _pageSize).Take(_pageSize).ToListAsync();
                total = await query.CountAsync();
			}
            else
            {
				total = query.Where(i => i.Header.ToLower().Contains(search.ToLower())).Count();
                results = await query.Where(i => i.Header.ToLower().Contains(search.ToLower())).
                    Skip((page - 1) * _pageSize).Take(_pageSize).ToListAsync();
			}

			var model = new GetNewsResultModel()
            {
                NewsList = results,
                Total = total
            };

            return model;
        }

        public async Task<bool> UpdateNews(int id, News updatedNews)
        {
            var item = await _dbContext.News.FindAsync(id);

            if (item == null)
                return false;

            item.Header = updatedNews.Header;

            await _dbContext.SaveChangesAsync();

            return true;
        }
	}
}
