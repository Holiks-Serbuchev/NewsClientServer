using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.Models;
using Server.Services;

namespace Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NewsController : ControllerBase
    {
        private readonly ILogger<NewsController> _logger;
        private readonly INewsService _newsService;

        public NewsController(ILogger<NewsController> logger, INewsService newsService)
        {
            _logger = logger;
            _newsService = newsService;
        }

        [HttpGet(Name = "GetNews")]
        public async Task<GetNewsResultModel> Get(int page = 1, string search = "")
        {
			var result = await _newsService.GetNews(page, search);

			return result;
        }

		[HttpPut(Name = "UpdateNews")]
		public async Task<bool> Update(int id, [FromBody] News updatedNews)
        {
			var result = await _newsService.UpdateNews(id, updatedNews);

			return result;
        }
    }
}
