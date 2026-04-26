using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTO;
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
    public partial class LoansForm : Form
    {
        private LoanInfo Loans;

        public LoansForm()
        {
            InitializeComponent();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            var repo = LibraryRepos.Instance;
            dgv_LoanData.DataSource = null;
            dgv_LoanData.DataSource = repo.GetLoadDisplay();
        }

        private void btn_Barrow_Click(object sender, EventArgs e)
        {
            BarrowerBookForm loaner = new BarrowerBookForm();
            loaner.StartPosition = FormStartPosition.CenterParent;
            loaner.ShowDialog(this);
            RefreshGrid();
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            if (dgv_LoanData.CurrentRow == null) return;

            int loanID = (int)dgv_LoanData.CurrentRow.Cells["LoanID"].Value;

            var repo = LibraryRepos.Instance;


            var loaning = repo.Loan.FirstOrDefault(l => l.LoanID == loanID);

            if (loaning == null) return;

            if (loaning.Status == "Returned!")
            {
                MessageBox.Show("Book Returned!", "NOTICE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            loaning.Status = "Returned!";
            loaning.Date_Returned = DateTime.Now;

            var book = repo.FindBookID(loaning.BookID);

            if (book != null)
            {
                book.availableCopies++;
            }

            if (book.availableCopies > book.totalCopies) { book.availableCopies = book.totalCopies; }

            repo.SaveList();
            RefreshGrid();
        }

        private void DataSearch()
        {
            var repo = LibraryRepos.Instance;
            var loanList = repo.GetLoadDisplay();

            loanList.Insert(0, new LoadDisplay { LoanID = 0, BarrowerName = "All Loans" });

            cmbBox_LoanOptions.DataSource = null;
            cmbBox_LoanOptions.DataSource = loanList;

            cmbBox_LoanOptions.DisplayMember = "LoanID";
            cmbBox_LoanOptions.ValueMember = "LoanID";
        }

        private void dgv_LoanData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void LoansForm_Load(object sender, EventArgs e)
        {
            DataSearch();
            RefreshGrid();
        }

        private void cmbBox_LoanOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBox_LoanOptions.SelectedItem == null) return;

            var select = cmbBox_LoanOptions.SelectedItem as LoadDisplay;
            var repo = LibraryRepos.Instance;

            if (select == null) return;

            if (select.LoanID == 0)
            {
                RefreshGrid();
                return;
            }

            var check = repo.GetLoadDisplay().Where(l => l.LoanID == select.LoanID).ToList();

            dgv_LoanData.DataSource = null;
            dgv_LoanData.DataSource = check;
        }
    }
}
