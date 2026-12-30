namespace SelfInv_Project
{
    partial class frmReportInfo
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
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.btnFinshStockTake = new System.Windows.Forms.Button();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.txtIncreasevalue = new System.Windows.Forms.TextBox();
            this.txtDeficitamount = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.AllowUserToOrderColumns = true;
            this.dgvReport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvReport.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvReport.BackgroundColor = System.Drawing.Color.Beige;
            this.dgvReport.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Location = new System.Drawing.Point(12, 12);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.Size = new System.Drawing.Size(961, 378);
            this.dgvReport.TabIndex = 1;
            // 
            // btnFinshStockTake
            // 
            this.btnFinshStockTake.Font = new System.Drawing.Font("Tahoma", 12F);
            this.btnFinshStockTake.Location = new System.Drawing.Point(12, 434);
            this.btnFinshStockTake.Name = "btnFinshStockTake";
            this.btnFinshStockTake.Size = new System.Drawing.Size(153, 42);
            this.btnFinshStockTake.TabIndex = 7;
            this.btnFinshStockTake.Text = "Finsh Stock Take";
            this.btnFinshStockTake.UseVisualStyleBackColor = true;
            this.btnFinshStockTake.Click += new System.EventHandler(this.btnFinshStockTake_Click);
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrintReport.Font = new System.Drawing.Font("Tahoma", 12F);
            this.btnPrintReport.Location = new System.Drawing.Point(876, 434);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(110, 42);
            this.btnPrintReport.TabIndex = 9;
            this.btnPrintReport.Text = "Print Report";
            this.btnPrintReport.UseVisualStyleBackColor = true;
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);
            // 
            // txtIncreasevalue
            // 
            this.txtIncreasevalue.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIncreasevalue.Location = new System.Drawing.Point(210, 434);
            this.txtIncreasevalue.Name = "txtIncreasevalue";
            this.txtIncreasevalue.Size = new System.Drawing.Size(199, 26);
            this.txtIncreasevalue.TabIndex = 10;
            // 
            // txtDeficitamount
            // 
            this.txtDeficitamount.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDeficitamount.Location = new System.Drawing.Point(601, 434);
            this.txtDeficitamount.Name = "txtDeficitamount";
            this.txtDeficitamount.Size = new System.Drawing.Size(207, 26);
            this.txtDeficitamount.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(597, 412);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(129, 19);
            this.label1.TabIndex = 12;
            this.label1.Text = "Deficit amount";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(206, 412);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 19);
            this.label2.TabIndex = 13;
            this.label2.Text = "Increase value";
            // 
            // frmReportInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(998, 488);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtDeficitamount);
            this.Controls.Add(this.txtIncreasevalue);
            this.Controls.Add(this.btnPrintReport);
            this.Controls.Add(this.btnFinshStockTake);
            this.Controls.Add(this.dgvReport);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReportInfo";
            this.Text = "Report Stock Take";
            this.Load += new System.EventHandler(this.frmReportInfo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Button btnFinshStockTake;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.TextBox txtIncreasevalue;
        private System.Windows.Forms.TextBox txtDeficitamount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}