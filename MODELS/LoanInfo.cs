using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.MODELS
{
    [Serializable]
    public class LoanInfo
    {
        public int LoanID { get; set; }
        public int BarrowerID { get; set; }
        public int BookID { get; set; }
        public DateTime Date_Barrowed { get; set; }
        public DateTime? Date_Returned { get; set; }
        public string Status { get; set; }
    }
}
