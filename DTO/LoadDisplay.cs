using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.DTO
{
    public class LoadDisplay
    {
        public int LoanID { get; set; }
        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }
        public string BarrowerName { get; set; }
        public DateTime DateBarrowed { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? DateReturned { get; set; }
        public string Status { get; set; }


    }
}
