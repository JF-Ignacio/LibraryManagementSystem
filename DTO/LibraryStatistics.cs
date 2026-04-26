using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.DTO
{
    public class LibraryStatistics
    {
        public int TotalBooks { get; set; }
        public int Total_Copies { get; set; }
        public int AvailablCopies { get; set; }
        public int TotalBarrowers { get; set; }
        public int ActiveLoans { get; set; }
        public int OverDueLoans { get; set; }
        public int ReturnedLoans { get; set; }
        public int TotalLoans { get; set; }
        public int AverageCopies { get; set; }
    }
}
