using LibraryManagementSystem.Data;
using LibraryManagementSystem.FORMS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class Form1 : Form
    {
        public BookForm book;
        public Form1()
        {

            InitializeComponent();

            TotalDashBoard();

            btn_Book.Click += (s, e) => OpenChild(new BookForm());
            btn_barrow.Click += (s, e) => OpenChild(new BarrowersInfoForm());
            btn_Loan.Click += (s, e) => OpenChild(new LoansForm());
            btn_dash.Click += (s, e) => TotalDashBoard();
            

        }
        private void TotalDashBoard()
        {
            var repo = LibraryRepos.Instance;
            var stats = repo.GetStatistics();

            lbl_TotalBarrowers.Text = stats.TotalBarrowers.ToString();
            lbl_totalBooks.Text = stats.TotalBooks.ToString();
            lbl_ActiveLoans.Text = stats.ActiveLoans.ToString();
            lbl_AvailCopies.Text = stats.AvailablCopies.ToString();
            lbl_OverDueLoans.Text = stats.OverDueLoans.ToString();
            lbl_ReturnedLoans.Text = stats.ReturnedLoans.ToString();

            lbl_TotalLoans.Text = stats.TotalLoans.ToString();
            lbl_TotalCopies.Text = stats.Total_Copies.ToString();

        }
        private void OpenChild(Form form)
        {
            form.StartPosition = FormStartPosition.CenterScreen;
            form.ShowDialog(this);

            TotalDashBoard();

        }


        private void lbl_TotalBarrowers_Click(object sender, EventArgs e)
        {

        }

        private void lbl_AvailCopies_Click(object sender, EventArgs e)
        {

        }
    }
}
