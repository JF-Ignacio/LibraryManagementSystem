namespace LibraryManagementSystem.FORMS
{
    partial class BookForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.txt_Search = new System.Windows.Forms.TextBox();
            this.cmbBox_BookGenre = new System.Windows.Forms.ComboBox();
            this.btn_AddBook = new System.Windows.Forms.Button();
            this.btn_EditBook = new System.Windows.Forms.Button();
            this.btn_Delete = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.lbl_Count = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Green;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.txt_Search);
            this.panel1.Controls.Add(this.cmbBox_BookGenre);
            this.panel1.Location = new System.Drawing.Point(0, -2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(799, 64);
            this.panel1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Lucida Console", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(619, 23);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(160, 28);
            this.button1.TabIndex = 1;
            this.button1.Text = "Search";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txt_Search
            // 
            this.txt_Search.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Search.Location = new System.Drawing.Point(204, 25);
            this.txt_Search.Name = "txt_Search";
            this.txt_Search.Size = new System.Drawing.Size(409, 26);
            this.txt_Search.TabIndex = 2;
            // 
            // cmbBox_BookGenre
            // 
            this.cmbBox_BookGenre.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.cmbBox_BookGenre.Font = new System.Drawing.Font("Microsoft YaHei", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBox_BookGenre.ForeColor = System.Drawing.Color.Black;
            this.cmbBox_BookGenre.FormattingEnabled = true;
            this.cmbBox_BookGenre.Items.AddRange(new object[] {
            "All Genre",
            "Scie-Fi",
            "Horror",
            "Action",
            "RomCom",
            "Drama",
            "Comedy",
            "Adventure",
            "Educational"});
            this.cmbBox_BookGenre.Location = new System.Drawing.Point(11, 22);
            this.cmbBox_BookGenre.Name = "cmbBox_BookGenre";
            this.cmbBox_BookGenre.Size = new System.Drawing.Size(186, 31);
            this.cmbBox_BookGenre.TabIndex = 1;
            // 
            // btn_AddBook
            // 
            this.btn_AddBook.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btn_AddBook.Font = new System.Drawing.Font("Leelawadee UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_AddBook.Location = new System.Drawing.Point(12, 386);
            this.btn_AddBook.Name = "btn_AddBook";
            this.btn_AddBook.Size = new System.Drawing.Size(171, 52);
            this.btn_AddBook.TabIndex = 3;
            this.btn_AddBook.Text = "Add book";
            this.btn_AddBook.UseVisualStyleBackColor = false;
            this.btn_AddBook.Click += new System.EventHandler(this.btn_AddBook_Click);
            // 
            // btn_EditBook
            // 
            this.btn_EditBook.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btn_EditBook.Font = new System.Drawing.Font("Leelawadee UI Semilight", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_EditBook.Location = new System.Drawing.Point(189, 386);
            this.btn_EditBook.Name = "btn_EditBook";
            this.btn_EditBook.Size = new System.Drawing.Size(171, 52);
            this.btn_EditBook.TabIndex = 4;
            this.btn_EditBook.Text = "Edit";
            this.btn_EditBook.UseVisualStyleBackColor = false;
            this.btn_EditBook.Click += new System.EventHandler(this.btn_EditBook_Click);
            // 
            // btn_Delete
            // 
            this.btn_Delete.BackColor = System.Drawing.Color.PaleVioletRed;
            this.btn_Delete.Font = new System.Drawing.Font("Leelawadee UI Semilight", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Delete.Location = new System.Drawing.Point(366, 387);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new System.Drawing.Size(171, 52);
            this.btn_Delete.TabIndex = 5;
            this.btn_Delete.Text = "Delete";
            this.btn_Delete.UseVisualStyleBackColor = false;
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);
            // 
            // dgv
            // 
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(12, 68);
            this.dgv.Name = "dgv";
            this.dgv.RowHeadersWidth = 51;
            this.dgv.RowTemplate.Height = 24;
            this.dgv.Size = new System.Drawing.Size(776, 312);
            this.dgv.TabIndex = 6;
            // 
            // lbl_Count
            // 
            this.lbl_Count.AutoSize = true;
            this.lbl_Count.Font = new System.Drawing.Font("Bahnschrift SemiBold SemiConden", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Count.Location = new System.Drawing.Point(13, 7);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new System.Drawing.Size(157, 24);
            this.lbl_Count.TabIndex = 7;
            this.lbl_Count.Text = "BOOK/s RETRIEVE: ";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel2.Controls.Add(this.lbl_Count);
            this.panel2.Location = new System.Drawing.Point(546, 394);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(236, 39);
            this.panel2.TabIndex = 8;
            // 
            // BookForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.btn_Delete);
            this.Controls.Add(this.btn_EditBook);
            this.Controls.Add(this.btn_AddBook);
            this.Controls.Add(this.panel1);
            this.Name = "BookForm";
            this.Text = "BookForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cmbBox_BookGenre;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txt_Search;
        private System.Windows.Forms.Button btn_AddBook;
        private System.Windows.Forms.Button btn_EditBook;
        private System.Windows.Forms.Button btn_Delete;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label lbl_Count;
        private System.Windows.Forms.Panel panel2;
    }
}