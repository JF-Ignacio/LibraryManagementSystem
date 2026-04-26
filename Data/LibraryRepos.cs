using LibraryManagementSystem.DTO;
using LibraryManagementSystem.MODELS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Data
{
    public class LibraryRepos
    {
        private static LibraryRepos instance;
        public static LibraryRepos Instance => instance ?? (instance = new LibraryRepos());

        public List<BookInfo> Books { get; private set; }
        public List<BorrowerInfo> Borrower { get; private set; }
        public List<LoanInfo> Loan { get; private set; }

        private LibraryRepos()
        {
            Books = DataStore.StoreBooks();
            Borrower = DataStore.StoreBarrower();
            Loan = DataStore.StoreLoan();
        }
        public void SaveList()
        {
            DataStore.SaveBooks(Books);
            DataStore.SaveBarrower(Borrower);
            DataStore.SaveLoan(Loan);
           
        }

        public int bookID() => Books.Any() ? Books.Max(b => b.BookID) + 1 : 1;
        public int BorrowerID() => Borrower.Any() ? Borrower.Max(b => b.BarrowerID) + 1 : 1;
        public int LoanID() => Loan.Any() ? Loan.Max(b => b.LoanID) + 1 : 1;
        public BookInfo FindBookID(int id) => Books.FirstOrDefault(b => b.BookID == id);
        public BorrowerInfo FindBorrowerID(int id) => Borrower.FirstOrDefault(b => b.BarrowerID == id);

        public List<BookInfo> SearchBooks(string genre, string keyword)
        {
            var query = Books.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(b => b.Title.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                b.Author.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (!string.IsNullOrEmpty(genre) && genre != "All Genre")
            {
                query = query.Where(b => b.Genre == genre);
            }

            return query.OrderBy(b => b.Title).ToList();
        }

  
        public List<BorrowerInfo> SearchBorrower(string name, int bID)
        {
            var query = Borrower.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(b => b.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (bID > 0)
            {
                query = query.Where(b => b.BarrowerID == bID);
            }

            return query.OrderBy(b => b.Name).ToList();
        }

        public List<LoadDisplay> GetLoadDisplay()
        {
            var result = from loan in Loan
                         join book in Books on loan.BookID equals book.BookID into bookGroup
                         from book in bookGroup.DefaultIfEmpty()

                         join borrower in Borrower on loan.BarrowerID equals borrower.BarrowerID into borrowerGroup
                         from borrower in borrowerGroup.DefaultIfEmpty()

                         select new LoadDisplay
                         {
                             LoanID = loan.LoanID,
                             BookTitle = book?.Title ?? "Deleted Book",
                             BookAuthor = book?.Author ?? "-",
                             BarrowerName = borrower?.Name ?? "Deleted Borrower",
                             DateBarrowed = loan.Date_Barrowed,
                             DateReturned = loan.Date_Returned,
                             DueDate = loan.Date_Barrowed.AddDays(7),
                             Status = loan.Status
                         };

                         return result.ToList();
        }

        public LibraryStatistics GetStatistics()
        {
            CheckAvailableCopies();

            var libStats = new LibraryStatistics();

            libStats.TotalBooks = Books.Count;
            libStats.Total_Copies = Books.Sum(b => b.totalCopies);
            libStats.AvailablCopies = Books.Sum(b => b.availableCopies);

            libStats.TotalBarrowers = Borrower.Count;
            libStats.TotalLoans = Loan.Count;
            libStats.ActiveLoans = Loan.Count(l => l.Status == "Borrowed!");
            libStats.ReturnedLoans = Loan.Count(l => l.Status == "Returned!");

            libStats.OverDueLoans = Loan.Count(l => l.Status == "Borrowed" && l.Date_Barrowed.AddDays(7) < DateTime.Now);

            libStats.AverageCopies = Books.Count > 0 ? Books.Sum(b => b.totalCopies) / Books.Count : 0;

            return libStats;
        }

        public void CheckAvailableCopies()
        {
            foreach (var book in Books)
            {
                int borrowed = Loan.Count(l => l.BookID == book.BookID && l.Status == "Borrowed!");
                book.availableCopies = book.totalCopies - borrowed;
            }
        }
    }
}