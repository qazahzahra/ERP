using System.Data;
using WholesaleRetailERP.DAL;

namespace wholesaleERP.UI
{
    public class StockForm : Form
    {
        private readonly DataGridView dgvStock = new DataGridView();
        private readonly TextBox txtSearch = new TextBox();
        private readonly Label lblSummary = new Label();
        private DataTable stockTable = new DataTable();

        public StockForm()
        {
            BuildUi();
            Load += StockForm_Load;
        }

        private void BuildUi()
        {
            BackColor = Color.FromArgb(244, 247, 252);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 105,
                BackColor = Color.White
            };

            Label lblTitle = new Label
            {
                Text = "Stock Overview",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(32, 43, 56),
                Left = 18,
                Top = 14,
                AutoSize = true
            };

            Label lblSearch = new Label
            {
                Text = "Search Product",
                Left = 20,
                Top = 60,
                Width = 110
            };

            txtSearch.Left = 135;
            txtSearch.Top = 57;
            txtSearch.Width = 260;
            txtSearch.TextChanged += txtSearch_TextChanged;

            Button btnRefresh = new Button
            {
                Text = "Refresh",
                Left = 410,
                Top = 56,
                Width = 90,
                Height = 32
            };
            btnRefresh.Click += (s, e) => LoadStock();

            lblSummary.Left = 530;
            lblSummary.Top = 58;
            lblSummary.Width = 260;
            lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSummary.ForeColor = Color.FromArgb(16, 61, 120);

            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSearch);
            header.Controls.Add(txtSearch);
            header.Controls.Add(btnRefresh);
            header.Controls.Add(lblSummary);

            dgvStock.Dock = DockStyle.Fill;
            FormStyler.StyleGrid(dgvStock);

            Controls.Add(dgvStock);
            Controls.Add(header);
        }

        private void StockForm_Load(object? sender, EventArgs e)
        {
            LoadStock();
        }

        private void LoadStock()
        {
            try
            {
                stockTable = new ReportDAL().GetStockReport();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (stockTable.Rows.Count == 0)
            {
                FormStyler.BindGrid(dgvStock, stockTable);
                lblSummary.Text = "Products: 0 | Units: 0";
                return;
            }

            string text = txtSearch.Text.Trim().Replace("'", "''");
            DataView view = stockTable.DefaultView;
            view.RowFilter = string.IsNullOrWhiteSpace(text)
                ? string.Empty
                : $"ProductName LIKE '%{text}%' OR CategoryName LIKE '%{text}%' OR Barcode LIKE '%{text}%'";

            FormStyler.BindGrid(dgvStock, view.ToTable());

            int productCount = dgvStock.Rows.Count;
            int units = 0;
            foreach (DataGridViewRow row in dgvStock.Rows)
            {
                units += Convert.ToInt32(row.Cells["StockQuantity"].Value);
            }

            lblSummary.Text = $"Products: {productCount} | Units: {units}";
        }
    }
}
