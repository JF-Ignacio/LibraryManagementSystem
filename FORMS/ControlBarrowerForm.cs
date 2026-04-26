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
    // ADD OR EDIT DATA
    public partial class ControlBarrowerForm : Form
    {
        private BorrowerInfo borrower;
        private bool isEdit;

        public ControlBarrowerForm(BorrowerInfo Borrower = null)
        {
            InitializeComponent();

            this.borrower = Borrower;
            isEdit = borrower != null; // may laman pwede edit 
            this.Text = isEdit ? "EDIT BORROWER INFO" : "ADD BORROWER INFO";
            this.BackColor = isEdit ? Color.Black : Color.White;

            if (isEdit)
            {
                GetEditFields();
                lbl_BarrowerName.BackColor = lbl_Email.BackColor = lbl_Email.BackColor = lbl_Membership.BackColor = Color.Black;
            }
        }

        private void GetEditFields()
        {
            txt_Name.Text = borrower.Name;
            txtBox_Email.Text = borrower.Email;
            txtBox_Contact.Text = borrower.Contact.ToString();
            dateTimePicker_Membership.Value = borrower.Membership_Date;
        }

        // SAVE BUTTON
        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_Name.Text) || string.IsNullOrWhiteSpace(txtBox_Email.Text))
            {
                MessageBox.Show("FIELDS ARE REQUIRED", "NOTICE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if(!int.TryParse(txtBox_Contact.Text, out int Num) || Num < 1)
            {
                MessageBox.Show("Contact number is required", "NOTICE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            var repo = LibraryRepos.Instance;

            if(!isEdit)
            {
                BorrowerInfo borrowerInfo = new BorrowerInfo();

                borrowerInfo.BarrowerID = repo.BorrowerID();
                borrowerInfo.Name = txt_Name.Text.Trim();
                borrowerInfo.Email = txtBox_Email.Text.Trim();
                borrowerInfo.Contact = Num;
                borrowerInfo.Membership_Date = dateTimePicker_Membership.Value;

                repo.Borrower.Add(borrowerInfo);
            }
            else
            {
                borrower.Name = txt_Name.Text;
                borrower.Email = txtBox_Email.Text;
                borrower.Contact = Num;
                borrower.Membership_Date = dateTimePicker_Membership.Value;
            }

            repo.SaveList();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}