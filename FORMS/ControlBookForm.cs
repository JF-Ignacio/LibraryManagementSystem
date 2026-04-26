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
    public partial class ControlBookForm : Form
    {
        private BookInfo book;
        private bool isEdit;
        
        public ControlBookForm(BookInfo _book = null)
        {
            InitializeComponent();
            book = _book;
            isEdit = _book != null;
            this.Text = isEdit ? "EDIT BOOK MANAGEMENT" : "ADD BOOK MANAGEMENT";
            this.BackColor = isEdit ? Color.Black : Color.White;
            
            if (isEdit)
            {
                FillEditFields();
                label1.ForeColor = label2.ForeColor = label3.ForeColor = label4.ForeColor = label5.ForeColor = label6.ForeColor = Color.White;
            }
            else
            {
                label1.ForeColor = label2.ForeColor = label3.ForeColor = label4.ForeColor = label5.ForeColor = label6.ForeColor = Color.Black;
            }
              
        }

        private void FillEditFields()
        {
            txtBox_Title.Text = book.Title;
            txtBox_Author.Text = book.Author;
            datePublished.Value = book.YearPublished;
            comboBox1.SelectedItem = book.Genre;
            txtBox_ISBN.Text = book.ISBN.ToString();
            txtBox_Copies.Text = book.totalCopies.ToString();
            txtBox_Copies.Text = book.availableCopies.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtBox_Author.Text) || string.IsNullOrWhiteSpace(txtBox_Title.Text))
            {
                MessageBox.Show("FIELDS MUST HAVE AN INFORMATION","NOTICE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtBox_Copies.Text, out int copies) || copies < 1)
            {
                MessageBox.Show("COPIES MUST BE NUMBER AND A REQUIRED FIELD" , "NOTICE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtBox_ISBN.Text, out int isbn) || isbn < 1)
            {
                MessageBox.Show("UNIQE ID BOOK IS REQUIRED", "NOTICE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if(comboBox1.SelectedItem == null)
            {
                MessageBox.Show("PLEASE INPUT GENRE", "NOTICE", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            var repo = LibraryRepos.Instance;

            if (!isEdit)
            {
                BookInfo books = new BookInfo();

                books.BookID = repo.bookID();
                books.Title = txtBox_Title.Text.Trim();
                books.Author = txtBox_Author.Text.Trim();
                books.YearPublished = datePublished.Value;
                books.Genre = comboBox1.SelectedItem.ToString(); 
                books.totalCopies = copies;
                books.availableCopies = copies;
                books.ISBN = isbn;

                repo.Books.Add(books);
            }
            else 
            {
                book.Title = txtBox_Title.Text;
                book.Author = txtBox_Author.Text;
                book.YearPublished = datePublished.Value;
                book.ISBN = isbn;
                book.totalCopies = copies;
                book.availableCopies = copies;
                book.Genre = comboBox1.SelectedItem.ToString();
            }

            repo.SaveList();
            this.Close();
        }


        private void btn_Cancel_Click(object sender, EventArgs e)
        {
        }

        private void txtBox_Copies_TextChanged(object sender, EventArgs e)
        {
            txtBox_Copies.Text = "";
        }
    }
}
