using LibraryManagementSystem.Data;
using LibraryManagementSystem.MODELS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem.FORMS
{

    public partial class BarrowerBookForm : Form
    {

        private bool isSave;

        public BarrowerBookForm()
        {
            InitializeComponent();

        }

        private BookInfo GetSelectedBook()
        {
            return cmbBox_BookSelect.SelectedItem as BookInfo;
        }

        private BorrowerInfo GetSelectedBorrower()
        {
            return cmbBox_BarrowerSelect.SelectedItem as BorrowerInfo;
        }
        private void GetData()
        {
            var repo = LibraryRepos.Instance;

            cmbBox_BookSelect.DataSource = null;
            cmbBox_BookSelect.DataSource = repo.Books;
            cmbBox_BookSelect.DisplayMember = "Title";
            cmbBox_BookSelect.ValueMember = "BookID";

            cmbBox_BarrowerSelect.DataSource = null;
            cmbBox_BarrowerSelect.DataSource = repo.Borrower;
            cmbBox_BarrowerSelect.DisplayMember = "Name";
            cmbBox_BarrowerSelect.ValueMember = "BarrowerID";
  
        }

        private void btn_Confirm_Click(object sender, EventArgs e)
        {
            var repo = LibraryRepos.Instance;
            var book = GetSelectedBook();
            var borrower = GetSelectedBorrower();

            if (book == null)
            {
                MessageBox.Show("Please select an Item", "LOAN NOTICE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            } 

            if (borrower == null)
            {
                MessageBox.Show("Please select an Item", "LOAN NOTICE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (book.availableCopies <= 0)
            {
                MessageBox.Show("No available Copies");
                return;
            }

            bool borrowerd = repo.Loan.Any(l => l.BookID == book.BookID && l.BarrowerID == borrower.BarrowerID && l.Status == "Borrowed" && l.Date_Barrowed == l.Date_Barrowed);

            LoanInfo Loaner = new LoanInfo()
            {
                LoanID = repo.LoanID(),
                BookID = book.BookID,
                BarrowerID = borrower.BarrowerID,
                Date_Barrowed = dateTimePicker1.Value,
                Date_Returned = null,
                Status = "Borrowed!"
            };

            repo.Loan.Add(Loaner);
            book.availableCopies--;
            repo.SaveList();
            this.Close();


        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BarrowerBookForm_Load(object sender, EventArgs e)
        {
            GetData();
        }
    }
}
