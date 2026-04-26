using LibraryManagementSystem.MODELS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem.Data
{
    public static class DataStore
    {
        // FOLDER
        private static readonly string DataFolder = Path.Combine(Application.StartupPath, "DataLibrary");

        // FILES
        private static readonly string BookFile = Path.Combine(DataFolder, "bookInfo.dat");
        private static readonly string BorrowerFile = Path.Combine(DataFolder, "borrowerInfo.dat");
        private static readonly string LoanFile = Path.Combine(DataFolder, "loanInfo.dat");

        static DataStore()
        {
            if (!Directory.Exists(DataFolder)) {  Directory.CreateDirectory(DataFolder); }
        }

        private static void Save<T> (string path,  T data)
        {
            using (var fs = new FileStream(path, FileMode.Create))
            {
                var formatter = new BinaryFormatter();
                formatter.Serialize(fs, data);
            }
        }
        private static T Store<T> (string path)
        {
            if(!File.Exists(path)) { return default(T); }

            try
            {
                using (var fs = new FileStream(path, FileMode.Open))
                {
                    var formatter = new BinaryFormatter();
                    return (T)formatter.Deserialize(fs);
                }
            }
            catch { return default(T); }
        }

        // BOOKS
        public static void SaveBooks (List<BookInfo> Books) => Save(BookFile, Books);
        public static List<BookInfo> StoreBooks() => Store<List<BookInfo>>(BookFile) ?? new List<BookInfo>();

        // BARROWERS
        public static void SaveBarrower(List<BorrowerInfo> Borrowerlist) => Save(BorrowerFile, Borrowerlist);
        public static List<BorrowerInfo> StoreBarrower() => Store<List<BorrowerInfo>>(BorrowerFile) ?? new List<BorrowerInfo>();
        
        // LOANS
        public static void SaveLoan(List<LoanInfo> LoanList) => Save(LoanFile, LoanList);
        public static List<LoanInfo> StoreLoan() => Store<List<LoanInfo>>(LoanFile) ?? new List<LoanInfo>();



    }
}
