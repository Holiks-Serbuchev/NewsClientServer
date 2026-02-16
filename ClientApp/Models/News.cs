using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientApp.Models
{
    public class News
    {
		public int Id { get; set; }
		public string Header { get; set; } = string.Empty;
		public DateTime Date { get; set; }
		public int Important { get; set; }
	}
}
