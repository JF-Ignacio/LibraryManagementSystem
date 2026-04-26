namespace LibraryManagementSystem.FORMS
{
    partial class ControlBarrowerForm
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
            this.txt_Name = new System.Windows.Forms.TextBox();
            this.lbl_BarrowerName = new System.Windows.Forms.Label();
            this.lbl_Email = new System.Windows.Forms.Label();
            this.txtBox_Email = new System.Windows.Forms.TextBox();
            this.lbl_Contact = new System.Windows.Forms.Label();
            this.txtBox_Contact = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.lbl_Membership = new System.Windows.Forms.Label();
            this.dateTimePicker_Membership = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // txt_Name
            // 
            this.txt_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Name.Location = new System.Drawing.Point(43, 77);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new System.Drawing.Size(392, 32);
            this.txt_Name.TabIndex = 0;
            // 
            // lbl_BarrowerName
            // 
            this.lbl_BarrowerName.AutoSize = true;
            this.lbl_BarrowerName.Location = new System.Drawing.Point(40, 48);
            this.lbl_BarrowerName.Name = "lbl_BarrowerName";
            this.lbl_BarrowerName.Size = new System.Drawing.Size(44, 16);
            this.lbl_BarrowerName.TabIndex = 1;
            this.lbl_BarrowerName.Text = "Name";
            // 
            // lbl_Email
            // 
            this.lbl_Email.AutoSize = true;
            this.lbl_Email.Location = new System.Drawing.Point(40, 135);
            this.lbl_Email.Name = "lbl_Email";
            this.lbl_Email.Size = new System.Drawing.Size(41, 16);
            this.lbl_Email.TabIndex = 3;
            this.lbl_Email.Text = "Email";
            // 
            // txtBox_Email
            // 
            this.txtBox_Email.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBox_Email.Location = new System.Drawing.Point(43, 164);
            this.txtBox_Email.Name = "txtBox_Email";
            this.txtBox_Email.Size = new System.Drawing.Size(392, 32);
            this.txtBox_Email.TabIndex = 2;
            // 
            // lbl_Contact
            // 
            this.lbl_Contact.AutoSize = true;
            this.lbl_Contact.Location = new System.Drawing.Point(40, 220);
            this.lbl_Contact.Name = "lbl_Contact";
            this.lbl_Contact.Size = new System.Drawing.Size(103, 16);
            this.lbl_Contact.TabIndex = 5;
            this.lbl_Contact.Text = "Contact Number";
            // 
            // txtBox_Contact
            // 
            this.txtBox_Contact.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBox_Contact.Location = new System.Drawing.Point(43, 249);
            this.txtBox_Contact.Name = "txtBox_Contact";
            this.txtBox_Contact.Size = new System.Drawing.Size(392, 32);
            this.txtBox_Contact.TabIndex = 4;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.YellowGreen;
            this.button2.Location = new System.Drawing.Point(261, 400);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(174, 40);
            this.button2.TabIndex = 15;
            this.button2.Text = "SAVE";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Cancel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Cancel.Location = new System.Drawing.Point(43, 400);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(181, 40);
            this.btn_Cancel.TabIndex = 14;
            this.btn_Cancel.Text = "CANCEL";
            this.btn_Cancel.UseVisualStyleBackColor = false;
            // 
            // lbl_Membership
            // 
            this.lbl_Membership.AutoSize = true;
            this.lbl_Membership.Location = new System.Drawing.Point(40, 302);
            this.lbl_Membership.Name = "lbl_Membership";
            this.lbl_Membership.Size = new System.Drawing.Size(122, 16);
            this.lbl_Membership.TabIndex = 17;
            this.lbl_Membership.Text = "Memebership Date";
            // 
            // dateTimePicker_Membership
            // 
            this.dateTimePicker_Membership.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker_Membership.Location = new System.Drawing.Point(43, 332);
            this.dateTimePicker_Membership.Name = "dateTimePicker_Membership";
            this.dateTimePicker_Membership.Size = new System.Drawing.Size(334, 28);
            this.dateTimePicker_Membership.TabIndex = 18;
            // 
            // ControlBarrowerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(482, 467);
            this.Controls.Add(this.dateTimePicker_Membership);
            this.Controls.Add(this.lbl_Membership);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btn_Cancel);
            this.Controls.Add(this.lbl_Contact);
            this.Controls.Add(this.txtBox_Contact);
            this.Controls.Add(this.lbl_Email);
            this.Controls.Add(this.txtBox_Email);
            this.Controls.Add(this.lbl_BarrowerName);
            this.Controls.Add(this.txt_Name);
            this.Name = "ControlBarrowerForm";
            this.Text = "ControlBarrowerForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_Name;
        private System.Windows.Forms.Label lbl_BarrowerName;
        private System.Windows.Forms.Label lbl_Email;
        private System.Windows.Forms.TextBox txtBox_Email;
        private System.Windows.Forms.Label lbl_Contact;
        private System.Windows.Forms.TextBox txtBox_Contact;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.Label lbl_Membership;
        private System.Windows.Forms.DateTimePicker dateTimePicker_Membership;
    }
}