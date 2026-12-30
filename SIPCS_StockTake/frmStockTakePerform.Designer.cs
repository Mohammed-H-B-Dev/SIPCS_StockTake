namespace SelfInv_Project
{
    partial class frmStockTakePerform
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.btnCalculateAllowence = new System.Windows.Forms.Button();
            this.btnFinshStockTake = new System.Windows.Forms.Button();
            this.dgvProductsDetails = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductsDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnPrintReport);
            this.groupBox1.Controls.Add(this.btnCalculateAllowence);
            this.groupBox1.Controls.Add(this.btnFinshStockTake);
            this.groupBox1.Controls.Add(this.dgvProductsDetails);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 12F);
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1071, 537);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tilte";
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrintReport.Enabled = false;
            this.btnPrintReport.Font = new System.Drawing.Font("Tahoma", 12F);
            this.btnPrintReport.Location = new System.Drawing.Point(927, 489);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(132, 42);
            this.btnPrintReport.TabIndex = 6;
            this.btnPrintReport.Text = "Print Report";
            this.btnPrintReport.UseVisualStyleBackColor = true;
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);
            // 
            // btnCalculateAllowence
            // 
            this.btnCalculateAllowence.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCalculateAllowence.Font = new System.Drawing.Font("Tahoma", 12F);
            this.btnCalculateAllowence.Location = new System.Drawing.Point(219, 489);
            this.btnCalculateAllowence.Name = "btnCalculateAllowence";
            this.btnCalculateAllowence.Size = new System.Drawing.Size(212, 42);
            this.btnCalculateAllowence.TabIndex = 5;
            this.btnCalculateAllowence.Text = "Calculate Allowence";
            this.btnCalculateAllowence.UseVisualStyleBackColor = true;
            this.btnCalculateAllowence.Click += new System.EventHandler(this.btnCalculateAllowence_Click);
            // 
            // btnFinshStockTake
            // 
            this.btnFinshStockTake.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnFinshStockTake.Enabled = false;
            this.btnFinshStockTake.Font = new System.Drawing.Font("Tahoma", 12F);
            this.btnFinshStockTake.Location = new System.Drawing.Point(12, 489);
            this.btnFinshStockTake.Name = "btnFinshStockTake";
            this.btnFinshStockTake.Size = new System.Drawing.Size(175, 42);
            this.btnFinshStockTake.TabIndex = 4;
            this.btnFinshStockTake.Text = "Finsh Stock Take";
            this.btnFinshStockTake.UseVisualStyleBackColor = true;
            this.btnFinshStockTake.Click += new System.EventHandler(this.btnFinshStockTake_Click);
            // 
            // dgvProductsDetails
            // 
            this.dgvProductsDetails.AllowUserToAddRows = false;
            this.dgvProductsDetails.AllowUserToDeleteRows = false;
            this.dgvProductsDetails.AllowUserToOrderColumns = true;
            this.dgvProductsDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvProductsDetails.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvProductsDetails.BackgroundColor = System.Drawing.Color.Beige;
            this.dgvProductsDetails.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvProductsDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductsDetails.Location = new System.Drawing.Point(6, 46);
            this.dgvProductsDetails.Name = "dgvProductsDetails";
            this.dgvProductsDetails.ReadOnly = true;
            this.dgvProductsDetails.Size = new System.Drawing.Size(1065, 423);
            this.dgvProductsDetails.TabIndex = 0;
            // 
            // frmStockTakePerform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1071, 537);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmStockTakePerform";
            this.Text = "frmStockTakePerform";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmStockTakePerform_FormClosed);
            this.Load += new System.EventHandler(this.frmStockTakePerform_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductsDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvProductsDetails;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Button btnCalculateAllowence;
        private System.Windows.Forms.Button btnFinshStockTake;
    }
}