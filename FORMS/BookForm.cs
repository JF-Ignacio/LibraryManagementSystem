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
    public partial class BookForm : Form
    {

        public BookForm()
        {
            InitializeComponent();
            cmbBox_BookGenre.SelectedIndex = 0;
            RefreshGrid();
        }

        private void RefreshGrid(List<BookInfo> books = null)
        {
            var repo = LibraryRepos.Instance;
            var bookList = books ?? repo.Books.ToList();
            dgv.DataSource = null;
            dgv.DataSource = bookList;
            lbl_Count.Text = $"Book/s Retrieved: {bookList.Count}";
        }
        private void btn_AddBook_Click(object sender, EventArgs e)
        {
            ControlBookForm bookAdd = new ControlBookForm();
            bookAdd.StartPosition = FormStartPosition.CenterScreen;
            bookAdd.ShowDialog(this);
            RefreshGrid();
        }

        private void btn_EditBook_Click(object sender, EventArgs e)
        {
            if (!SelectFromDataGrid(out int bookID)) return;
            var repo = LibraryRepos.Instance;
            var selectedBook = repo.FindBookID(bookID);


            using (ControlBookForm bookAdd = new ControlBookForm(selectedBook))
            {
                bookAdd.StartPosition = FormStartPosition.CenterScreen;

                if (bookAdd.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshGrid();
                }
            }

        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (!SelectFromDataGrid(out int bookID)) return;
            var repo = LibraryRepos.Instance;   

            if (MessageBox.Show("Do you want to delete this item? ", "DELETE NOTICE", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var selectedBook = repo.FindBookID(bookID);
                repo.Books.Remove(selectedBook);
                repo.SaveList();
                RefreshGrid();
            }
        }

        private void Search()
        {
            var repo = LibraryRepos.Instance;
            var keyword = txt_Search.Text.Trim();
            var genre = cmbBox_BookGenre.SelectedItem.ToString();
            var result =  repo.SearchBooks(genre, keyword);
            RefreshGrid(result);
        }

        private bool SelectFromDataGrid(out int bookID)
        {
            bookID = 0;

            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select first!", "NOTICE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            else
            {
                bookID = (int)dgv.SelectedRows[0].Cells["BookID"].Value;
                return true;
            }
        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        // SEARCH BUTTON
        private void button1_Click(object sender, EventArgs e)
        {
            Search();
        }
    }
}
