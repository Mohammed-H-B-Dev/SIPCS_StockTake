namespace SelfInv_Project
{
    partial class frmHandedAnd_Received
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
            this.gbChooseUsers = new System.Windows.Forms.GroupBox();
            this.cmbHandedOrReceved3 = new System.Windows.Forms.ComboBox();
            this.cmbHandedOrReceved2 = new System.Windows.Forms.ComboBox();
            this.cmbHandedOrReceved1 = new System.Windows.Forms.ComboBox();
            this.cmbUsers3 = new System.Windows.Forms.ComboBox();
            this.cmbUsers2 = new System.Windows.Forms.ComboBox();
            this.cmbUsers1 = new System.Windows.Forms.ComboBox();
            this.txtRole3 = new System.Windows.Forms.TextBox();
            this.txtRole2 = new System.Windows.Forms.TextBox();
            this.txtRole1 = new System.Windows.Forms.TextBox();
            this.btnChoose = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.gbChooseUsers.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbChooseUsers
            // 
            this.gbChooseUsers.Controls.Add(this.cmbHandedOrReceved3);
            this.gbChooseUsers.Controls.Add(this.cmbHandedOrReceved2);
            this.gbChooseUsers.Controls.Add(this.cmbHandedOrReceved1);
            this.gbChooseUsers.Controls.Add(this.cmbUsers3);
            this.gbChooseUsers.Controls.Add(this.cmbUsers2);
            this.gbChooseUsers.Controls.Add(this.cmbUsers1);
            this.gbChooseUsers.Controls.Add(this.txtRole3);
            this.gbChooseUsers.Controls.Add(this.txtRole2);
            this.gbChooseUsers.Controls.Add(this.txtRole1);
            this.gbChooseUsers.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gbChooseUsers.Location = new System.Drawing.Point(2, 12);
            this.gbChooseUsers.Name = "gbChooseUsers";
            this.gbChooseUsers.Size = new System.Drawing.Size(786, 157);
            this.gbChooseUsers.TabIndex = 0;
            this.gbChooseUsers.TabStop = false;
            this.gbChooseUsers.Text = "Choose Users";
            // 
            // cmbHandedOrReceved3
            // 
            this.cmbHandedOrReceved3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHandedOrReceved3.FormattingEnabled = true;
            this.cmbHandedOrReceved3.Items.AddRange(new object[] {
            "Handed By",
            "Received By",
            "Handed And Received By",
            "UnHanded And UnReceived By"});
            this.cmbHandedOrReceved3.Location = new System.Drawing.Point(483, 105);
            this.cmbHandedOrReceved3.Name = "cmbHandedOrReceved3";
            this.cmbHandedOrReceved3.Size = new System.Drawing.Size(259, 27);
            this.cmbHandedOrReceved3.TabIndex = 11;
            // 
            // cmbHandedOrReceved2
            // 
            this.cmbHandedOrReceved2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHandedOrReceved2.FormattingEnabled = true;
            this.cmbHandedOrReceved2.Items.AddRange(new object[] {
            "Handed By",
            "Received By",
            "Handed And Received By",
            "UnHanded And UnReceived By"});
            this.cmbHandedOrReceved2.Location = new System.Drawing.Point(483, 72);
            this.cmbHandedOrReceved2.Name = "cmbHandedOrReceved2";
            this.cmbHandedOrReceved2.Size = new System.Drawing.Size(259, 27);
            this.cmbHandedOrReceved2.TabIndex = 10;
            this.cmbHandedOrReceved2.SelectedIndexChanged += new System.EventHandler(this.cmbHandedOrReceved2_SelectedIndexChanged);
            // 
            // cmbHandedOrReceved1
            // 
            this.cmbHandedOrReceved1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHandedOrReceved1.FormattingEnabled = true;
            this.cmbHandedOrReceved1.Items.AddRange(new object[] {
            "Handed By",
            "Received By",
            "Handed And Received By",
            "UnHanded And UnReceived By"});
            this.cmbHandedOrReceved1.Location = new System.Drawing.Point(483, 39);
            this.cmbHandedOrReceved1.Name = "cmbHandedOrReceved1";
            this.cmbHandedOrReceved1.Size = new System.Drawing.Size(259, 27);
            this.cmbHandedOrReceved1.TabIndex = 9;
            // 
            // cmbUsers3
            // 
            this.cmbUsers3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUsers3.FormattingEnabled = true;
            this.cmbUsers3.Location = new System.Drawing.Point(0, 105);
            this.cmbUsers3.Name = "cmbUsers3";
            this.cmbUsers3.Size = new System.Drawing.Size(267, 27);
            this.cmbUsers3.TabIndex = 8;
            // 
            // cmbUsers2
            // 
            this.cmbUsers2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUsers2.FormattingEnabled = true;
            this.cmbUsers2.Location = new System.Drawing.Point(0, 72);
            this.cmbUsers2.Name = "cmbUsers2";
            this.cmbUsers2.Size = new System.Drawing.Size(267, 27);
            this.cmbUsers2.TabIndex = 7;
            // 
            // cmbUsers1
            // 
            this.cmbUsers1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUsers1.FormattingEnabled = true;
            this.cmbUsers1.Location = new System.Drawing.Point(0, 39);
            this.cmbUsers1.Name = "cmbUsers1";
            this.cmbUsers1.Size = new System.Drawing.Size(267, 27);
            this.cmbUsers1.TabIndex = 6;
            // 
            // txtRole3
            // 
            this.txtRole3.Location = new System.Drawing.Point(279, 105);
            this.txtRole3.Name = "txtRole3";
            this.txtRole3.ReadOnly = true;
            this.txtRole3.Size = new System.Drawing.Size(198, 27);
            this.txtRole3.TabIndex = 5;
            // 
            // txtRole2
            // 
            this.txtRole2.Location = new System.Drawing.Point(279, 72);
            this.txtRole2.Name = "txtRole2";
            this.txtRole2.ReadOnly = true;
            this.txtRole2.Size = new System.Drawing.Size(198, 27);
            this.txtRole2.TabIndex = 4;
            // 
            // txtRole1
            // 
            this.txtRole1.Location = new System.Drawing.Point(279, 39);
            this.txtRole1.Name = "txtRole1";
            this.txtRole1.ReadOnly = true;
            this.txtRole1.Size = new System.Drawing.Size(198, 27);
            this.txtRole1.TabIndex = 3;
            // 
            // btnChoose
            // 
            this.btnChoose.Font = new System.Drawing.Font("Tahoma", 12F);
            this.btnChoose.Location = new System.Drawing.Point(2, 175);
            this.btnChoose.Name = "btnChoose";
            this.btnChoose.Size = new System.Drawing.Size(148, 28);
            this.btnChoose.TabIndex = 1;
            this.btnChoose.Text = "OK";
            this.btnChoose.UseVisualStyleBackColor = true;
            this.btnChoose.Click += new System.EventHandler(this.btnChoose_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 12F);
            this.btnClose.Location = new System.Drawing.Point(640, 175);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(148, 28);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmHandedAnd_Received
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 215);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnChoose);
            this.Controls.Add(this.gbChooseUsers);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmHandedAnd_Received";
            this.Text = " Handed And Received";
            this.Load += new System.EventHandler(this.frmHandedAnd_Received_Load);
            this.gbChooseUsers.ResumeLayout(false);
            this.gbChooseUsers.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbChooseUsers;
        private System.Windows.Forms.ComboBox cmbHandedOrReceved3;
        private System.Windows.Forms.ComboBox cmbHandedOrReceved2;
        private System.Windows.Forms.ComboBox cmbHandedOrReceved1;
        private System.Windows.Forms.ComboBox cmbUsers3;
        private System.Windows.Forms.ComboBox cmbUsers2;
        private System.Windows.Forms.ComboBox cmbUsers1;
        private System.Windows.Forms.TextBox txtRole3;
        private System.Windows.Forms.TextBox txtRole2;
        private System.Windows.Forms.TextBox txtRole1;
        private System.Windows.Forms.Button btnChoose;
        private System.Windows.Forms.Button btnClose;
    }
}