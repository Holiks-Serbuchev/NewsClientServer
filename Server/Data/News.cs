namespace Server.Data
{
    public class News
    {
        public int Id { get; set; }
        public string Header { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int Important { get; set; }
    }
}