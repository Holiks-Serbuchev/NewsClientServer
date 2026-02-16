using Server.Data;
using Server.Models;

namespace Server.Repository
{
    public interface INewsRepository
    {
		public Task<GetNewsResultModel> GetNews(int page, string search = "");
		public Task<bool> UpdateNews(int id, News updatedNews);
	}
}
