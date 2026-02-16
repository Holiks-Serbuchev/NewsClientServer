namespace ClientApp.Models
{
	public class GetNewsResultModel
	{
		public List<News> NewsList { get; set; }
		public int Total { get; set; } = 0;
	}
}
