namespace LibraryManagementSystem.FORMS
{
    partial class BarrowersInfoForm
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
            this.btn_Search = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_RemoveBarrower = new System.Windows.Forms.Button();
            this.btn_EditBarrower = new System.Windows.Forms.Button();
            this.btn_AddBarrower = new System.Windows.Forms.Button();
            this.dgvBorrower = new System.Windows.Forms.DataGridView();
            this.txt_ID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBorrower)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txt_ID);
            this.panel1.Controls.Add(this.btn_Search);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Location = new System.Drawing.Point(-2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(630, 77);
            this.panel1.TabIndex = 0;
            // 
            // btn_Search
            // 
            this.btn_Search.Font = new System.Drawing.Font("Segoe UI Variable Text", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search.Location = new System.Drawing.Point(509, 30);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(110, 34);
            this.btn_Search.TabIndex = 2;
            this.btn_Search.Text = "Search";
            this.btn_Search.UseVisualStyleBackColor = true;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(115, 31);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(388, 32);
            this.textBox1.TabIndex = 2;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel2.Controls.Add(this.btn_RemoveBarrower);
            this.panel2.Controls.Add(this.btn_EditBarrower);
            this.panel2.Controls.Add(this.btn_AddBarrower);
            this.panel2.Location = new System.Drawing.Point(-2, 524);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(630, 77);
            this.panel2.TabIndex = 1;
            // 
            // btn_RemoveBarrower
            // 
            this.btn_RemoveBarrower.Font = new System.Drawing.Font("Segoe UI Variable Text", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_RemoveBarrower.Location = new System.Drawing.Point(411, 17);
            this.btn_RemoveBarrower.Name = "btn_RemoveBarrower";
            this.btn_RemoveBarrower.Size = new System.Drawing.Size(145, 44);
            this.btn_RemoveBarrower.TabIndex = 5;
            this.btn_RemoveBarrower.Text = "REMOVE";
            this.btn_RemoveBarrower.UseVisualStyleBackColor = true;
            this.btn_RemoveBarrower.Click += new System.EventHandler(this.btn_RemoveBarrower_Click);
            // 
            // btn_EditBarrower
            // 
            this.btn_EditBarrower.Font = new System.Drawing.Font("Segoe UI Variable Text", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_EditBarrower.Location = new System.Drawing.Point(243, 16);
            this.btn_EditBarrower.Name = "btn_EditBarrower";
            this.btn_EditBarrower.Size = new System.Drawing.Size(145, 44);
            this.btn_EditBarrower.TabIndex = 4;
            this.btn_EditBarrower.Text = "EDIT";
            this.btn_EditBarrower.UseVisualStyleBackColor = true;
            this.btn_EditBarrower.Click += new System.EventHandler(this.btn_EditBarrower_Click);
            // 
            // btn_AddBarrower
            // 
            this.btn_AddBarrower.Font = new System.Drawing.Font("Segoe UI Variable Text", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_AddBarrower.Location = new System.Drawing.Point(68, 17);
            this.btn_AddBarrower.Name = "btn_AddBarrower";
            this.btn_AddBarrower.Size = new System.Drawing.Size(145, 44);
            this.btn_AddBarrower.TabIndex = 3;
            this.btn_AddBarrower.Text = "ADD";
            this.btn_AddBarrower.UseVisualStyleBackColor = true;
            this.btn_AddBarrower.Click += new System.EventHandler(this.btn_AddBarrower_Click);
            // 
            // dgvBorrower
            // 
            this.dgvBorrower.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBorrower.Location = new System.Drawing.Point(12, 85);
            this.dgvBorrower.Name = "dgvBorrower";
            this.dgvBorrower.RowHeadersWidth = 51;
            this.dgvBorrower.RowTemplate.Height = 24;
            this.dgvBorrower.Size = new System.Drawing.Size(605, 433);
            this.dgvBorrower.TabIndex = 2;
            // 
            // txt_ID
            // 
            this.txt_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ID.Location = new System.Drawing.Point(14, 31);
            this.txt_ID.Name = "txt_ID";
            this.txt_ID.Size = new System.Drawing.Size(95, 32);
            this.txt_ID.TabIndex = 3;
            this.txt_ID.TextChanged += new System.EventHandler(this.txt_ID_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Search ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(115, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Search Name";
            // 
            // BarrowersInfoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(629, 603);
            this.Controls.Add(this.dgvBorrower);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Name = "BarrowersInfoForm";
            this.Text = "BarrowersInfoForm";
            this.Load += new System.EventHandler(this.BarrowersInfoForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBorrower)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_RemoveBarrower;
        private System.Windows.Forms.Button btn_EditBarrower;
        private System.Windows.Forms.Button btn_AddBarrower;
        private System.Windows.Forms.DataGridView dgvBorrower;
        private System.Windows.Forms.TextBox txt_ID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}