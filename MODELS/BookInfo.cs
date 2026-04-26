using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.MODELS
{
    [Serializable]
    public class BookInfo
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public  int ISBN { get; set; }
        public  int totalCopies { get; set; }
        public int availableCopies { get; set; }
        public string Author { get; set; }
        public DateTime YearPublished { get; set; }
    }
}
