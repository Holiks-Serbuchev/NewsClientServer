using Server.Data;
using Server.Models;

namespace Server.Services
{
    public interface INewsService
    {
		public Task<GetNewsResultModel> GetNews(int page, string search = "");
		public Task<bool> UpdateNews(int id, News updatedNews);

	}
}
