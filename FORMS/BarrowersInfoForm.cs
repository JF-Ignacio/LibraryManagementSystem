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

//BarrowersInfoForm >>>> ADD >> EDIT >>> REMOVE
// ControlBarrowersForm >>> ADD >> EDIT

namespace LibraryManagementSystem.FORMS
{
    public partial class BarrowersInfoForm : Form
    {
        public BarrowersInfoForm()
        {
            InitializeComponent();
        }

        private void RefreshGrid(List <BorrowerInfo> borrow = null)
        {
            var repo = LibraryRepos.Instance;
            var borrowerList = borrow ?? repo.Borrower.ToList();
            dgvBorrower.DataSource = null;
            dgvBorrower.DataSource = borrowerList;

        }

        private bool SelecetedBorrower(out int id)
        {
            id = 0;

            if (dgvBorrower.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please Select Item First", "SYSTEM NOTICE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            else
            {
                id = (int)dgvBorrower.SelectedRows[0].Cells["BarrowerID"].Value;
                return true;
            }
        }

        private void btn_AddBarrower_Click(object sender, EventArgs e)
        {
            ControlBarrowerForm borrowerForm = new ControlBarrowerForm();
            borrowerForm.StartPosition = FormStartPosition.CenterScreen;
            borrowerForm.ShowDialog(this);
            RefreshGrid();
        }

        private void btn_EditBarrower_Click(object sender, EventArgs e)
        {
            if (!SelecetedBorrower(out int id)) return;

            var repo = LibraryRepos.Instance;
            var selectBorrower = repo.FindBorrowerID(id);

            using (ControlBarrowerForm borrowerAdd = new ControlBarrowerForm(selectBorrower))
            {
                borrowerAdd.StartPosition = FormStartPosition.CenterParent;

                if (borrowerAdd.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshGrid();
                }
            }
        }

        private void BarrowersInfoForm_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btn_RemoveBarrower_Click(object sender, EventArgs e)
        {
            if (!SelecetedBorrower(out int id)) return;
            var repo = LibraryRepos.Instance;

            if(MessageBox.Show("Do you want to delete this item? ", "DELETE NOTICE", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var selectDelete = repo.FindBorrowerID(id);
                repo.Borrower.Remove(selectDelete);
                repo.SaveList();
                RefreshGrid();
            }
        }

        private void SearchBorrower()
        {
            var repo = LibraryRepos.Instance;
            var search = textBox1.Text.Trim();

            int.TryParse(txt_ID.Text, out int id);
            var select = repo.SearchBorrower(search, id);
            RefreshGrid(select);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            SearchBorrower();
        }

        private void txt_ID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
