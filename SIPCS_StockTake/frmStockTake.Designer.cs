namespace SelfInv_Project
{
    partial class frmStockTake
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvProductsDetails = new System.Windows.Forms.DataGridView();
            this.C_actual_qty_entered = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.C_system_qty_at_time = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.C_product_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.C_product_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAdd_Actuak_qty = new System.Windows.Forms.Button();
            this.btnPerformStocktake = new System.Windows.Forms.Button();
            this.btnCansole = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductsDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.dgvProductsDetails);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 12F);
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(974, 443);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tilte";
            // 
            // dgvProductsDetails
            // 
            this.dgvProductsDetails.AllowUserToAddRows = false;
            this.dgvProductsDetails.AllowUserToDeleteRows = false;
            this.dgvProductsDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvProductsDetails.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvProductsDetails.BackgroundColor = System.Drawing.Color.Beige;
            this.dgvProductsDetails.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvProductsDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductsDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.C_actual_qty_entered,
            this.C_system_qty_at_time,
            this.C_product_name,
            this.C_product_id});
            this.dgvProductsDetails.Location = new System.Drawing.Point(3, 23);
            this.dgvProductsDetails.Name = "dgvProductsDetails";
            this.dgvProductsDetails.ReadOnly = true;
            this.dgvProductsDetails.Size = new System.Drawing.Size(968, 398);
            this.dgvProductsDetails.TabIndex = 0;
            // 
            // C_actual_qty_entered
            // 
            this.C_actual_qty_entered.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle2.Format = "0";
            dataGridViewCellStyle2.NullValue = "0";
            this.C_actual_qty_entered.DefaultCellStyle = dataGridViewCellStyle2;
            this.C_actual_qty_entered.HeaderText = "actual_qty_entered";
            this.C_actual_qty_entered.Name = "C_actual_qty_entered";
            this.C_actual_qty_entered.ReadOnly = true;
            // 
            // C_system_qty_at_time
            // 
            this.C_system_qty_at_time.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.C_system_qty_at_time.HeaderText = "system_qty_at_time";
            this.C_system_qty_at_time.Name = "C_system_qty_at_time";
            this.C_system_qty_at_time.ReadOnly = true;
            // 
            // C_product_name
            // 
            this.C_product_name.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.C_product_name.HeaderText = "product_name";
            this.C_product_name.Name = "C_product_name";
            this.C_product_name.ReadOnly = true;
            // 
            // C_product_id
            // 
            this.C_product_id.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.C_product_id.HeaderText = "product_id";
            this.C_product_id.Name = "C_product_id";
            this.C_product_id.ReadOnly = true;
            // 
            // btnAdd_Actuak_qty
            // 
            this.btnAdd_Actuak_qty.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAdd_Actuak_qty.Font = new System.Drawing.Font("Tahoma", 12F);
            this.btnAdd_Actuak_qty.Location = new System.Drawing.Point(3, 449);
            this.btnAdd_Actuak_qty.Name = "btnAdd_Actuak_qty";
            this.btnAdd_Actuak_qty.Size = new System.Drawing.Size(124, 42);
            this.btnAdd_Actuak_qty.TabIndex = 1;
            this.btnAdd_Actuak_qty.Text = "Add qty F2";
            this.btnAdd_Actuak_qty.UseVisualStyleBackColor = true;
            this.btnAdd_Actuak_qty.Click += new System.EventHandler(this.btnActuak_qty_Click);
            // 
            // btnPerformStocktake
            // 
            this.btnPerformStocktake.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPerformStocktake.Font = new System.Drawing.Font("Tahoma", 12F);
            this.btnPerformStocktake.Location = new System.Drawing.Point(133, 449);
            this.btnPerformStocktake.Name = "btnPerformStocktake";
            this.btnPerformStocktake.Size = new System.Drawing.Size(212, 42);
            this.btnPerformStocktake.TabIndex = 2;
            this.btnPerformStocktake.Text = "Perform Stock Take";
            this.btnPerformStocktake.UseVisualStyleBackColor = true;
            this.btnPerformStocktake.Click += new System.EventHandler(this.btnPerformStocktake_Click);
            // 
            // btnCansole
            // 
            this.btnCansole.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCansole.Font = new System.Drawing.Font("Tahoma", 12F);
            this.btnCansole.Location = new System.Drawing.Point(838, 449);
            this.btnCansole.Name = "btnCansole";
            this.btnCansole.Size = new System.Drawing.Size(124, 42);
            this.btnCansole.TabIndex = 3;
            this.btnCansole.Text = "Cansole";
            this.btnCansole.UseVisualStyleBackColor = true;
            this.btnCansole.Click += new System.EventHandler(this.btnCansole_Click);
            // 
            // frmStockTake
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(974, 512);
            this.Controls.Add(this.btnCansole);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnPerformStocktake);
            this.Controls.Add(this.btnAdd_Actuak_qty);
            this.KeyPreview = true;
            this.Name = "frmStockTake";
            this.Text = " Stock Take";
            this.TransparencyKey = System.Drawing.SystemColors.ActiveBorder;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmStockTake_FormClosed);
            this.Load += new System.EventHandler(this.frmStockTake_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmStockTake_KeyDown);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductsDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvProductsDetails;
        private System.Windows.Forms.Button btnAdd_Actuak_qty;
        private System.Windows.Forms.Button btnPerformStocktake;
        private System.Windows.Forms.Button btnCansole;
        private System.Windows.Forms.DataGridViewTextBoxColumn C_actual_qty_entered;
        private System.Windows.Forms.DataGridViewTextBoxColumn C_system_qty_at_time;
        private System.Windows.Forms.DataGridViewTextBoxColumn C_product_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn C_product_id;
    }
}

