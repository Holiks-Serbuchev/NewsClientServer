using ClientApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientApp.Services
{
    public interface INewsClient
    {
		public Task<GetNewsResultModel?> FetchNews(int page, string search = "");
		public Task<bool> UpdateNews(News news);
	}
}
