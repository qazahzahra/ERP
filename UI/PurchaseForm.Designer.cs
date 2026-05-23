namespace wholesaleERP.UI
{
    partial class PurchaseForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvPurchases = new System.Windows.Forms.DataGridView();
            this.btnNewPurchase = new System.Windows.Forms.Button();
            this.btnDeletePurchase = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlButtons = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchases)).BeginInit();
            this.pnlHeader.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 50;
            this.pnlHeader.Name = "pnlHeader";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(150, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Purchases List";

            // dgvPurchases
            // 
            this.dgvPurchases.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPurchases.BackgroundColor = System.Drawing.Color.White;
            this.dgvPurchases.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPurchases.Location = new System.Drawing.Point(15, 65);
            this.dgvPurchases.Name = "dgvPurchases";
            this.dgvPurchases.RowHeadersWidth = 62;
            this.dgvPurchases.RowTemplate.Height = 33;
            this.dgvPurchases.Size = new System.Drawing.Size(870, 380);
            this.dgvPurchases.TabIndex = 0;

            // pnlButtons
            this.pnlButtons.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.pnlButtons.Controls.Add(this.btnNewPurchase);
            this.pnlButtons.Controls.Add(this.btnDeletePurchase);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Height = 60;
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(15);

            // btnNewPurchase
            // 
            this.btnNewPurchase.BackColor = System.Drawing.Color.FromArgb(0, 150, 0);
            this.btnNewPurchase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewPurchase.FlatAppearance.BorderSize = 0;
            this.btnNewPurchase.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNewPurchase.ForeColor = System.Drawing.Color.White;
            this.btnNewPurchase.Location = new System.Drawing.Point(15, 15);
            this.btnNewPurchase.Name = "btnNewPurchase";
            this.btnNewPurchase.Size = new System.Drawing.Size(150, 30);
            this.btnNewPurchase.TabIndex = 1;
            this.btnNewPurchase.Text = "➕ New Purchase";
            this.btnNewPurchase.UseVisualStyleBackColor = false;
            this.btnNewPurchase.Click += new System.EventHandler(this.btnNewPurchase_Click);

            this.btnDeletePurchase.BackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnDeletePurchase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletePurchase.FlatAppearance.BorderSize = 0;
            this.btnDeletePurchase.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeletePurchase.ForeColor = System.Drawing.Color.White;
            this.btnDeletePurchase.Location = new System.Drawing.Point(175, 15);
            this.btnDeletePurchase.Name = "btnDeletePurchase";
            this.btnDeletePurchase.Size = new System.Drawing.Size(160, 30);
            this.btnDeletePurchase.TabIndex = 2;
            this.btnDeletePurchase.Text = "Delete Purchase";
            this.btnDeletePurchase.UseVisualStyleBackColor = false;
            this.btnDeletePurchase.Click += new System.EventHandler(this.btnDeletePurchase_Click);
            // 
            // PurchaseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.ClientSize = new System.Drawing.Size(900, 520);
            this.Controls.Add(this.dgvPurchases);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlHeader);
            this.Name = "PurchaseForm";
            this.Text = "Purchases";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchases)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.DataGridView dgvPurchases;
        private System.Windows.Forms.Button btnNewPurchase;
        private System.Windows.Forms.Button btnDeletePurchase;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlButtons;
    }
}
