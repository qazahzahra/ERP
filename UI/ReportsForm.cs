using System.Data;
using WholesaleRetailERP.DAL;

namespace wholesaleERP.UI
{
    public class ReportsForm : Form
    {
        private readonly TabControl tabReports = new TabControl();
        private readonly DataGridView dgvSales = new DataGridView();
        private readonly DataGridView dgvPurchases = new DataGridView();
        private readonly DataGridView dgvCustomerLedger = new DataGridView();
        private readonly DataGridView dgvVendorLedger = new DataGridView();
        private readonly DateTimePicker dtpSalesFrom = new DateTimePicker();
        private readonly DateTimePicker dtpSalesTo = new DateTimePicker();
        private readonly DateTimePicker dtpPurchasesFrom = new DateTimePicker();
        private readonly DateTimePicker dtpPurchasesTo = new DateTimePicker();

        public ReportsForm()
        {
            BuildUi();
            Load += ReportsForm_Load;
        }

        private void BuildUi()
        {
            BackColor = Color.FromArgb(244, 247, 252);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.White
            };

            header.Controls.Add(new Label
            {
                Text = "Reports Center",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(32, 43, 56),
                Left = 18,
                Top = 16,
                AutoSize = true
            });

            tabReports.Dock = DockStyle.Fill;

            TabPage tabSales = CreateSalesTab();
            TabPage tabPurchases = CreatePurchasesTab();
            TabPage tabCustomerLedger = CreateLedgerTab("Customer Ledger", dgvCustomerLedger);
            TabPage tabVendorLedger = CreateLedgerTab("Vendor Ledger", dgvVendorLedger);

            tabReports.TabPages.Add(tabSales);
            tabReports.TabPages.Add(tabPurchases);
            tabReports.TabPages.Add(tabCustomerLedger);
            tabReports.TabPages.Add(tabVendorLedger);

            Controls.Add(tabReports);
            Controls.Add(header);
        }

        private TabPage CreateSalesTab()
        {
            TabPage page = new TabPage("Sales Report");
            Panel filters = CreateDateFilterPanel(dtpSalesFrom, dtpSalesTo, btnLoadSales_Click);
            dgvSales.Dock = DockStyle.Fill;
            FormStyler.StyleGrid(dgvSales);
            page.Controls.Add(dgvSales);
            page.Controls.Add(filters);
            return page;
        }

        private TabPage CreatePurchasesTab()
        {
            TabPage page = new TabPage("Purchase Report");
            Panel filters = CreateDateFilterPanel(dtpPurchasesFrom, dtpPurchasesTo, btnLoadPurchases_Click);
            dgvPurchases.Dock = DockStyle.Fill;
            FormStyler.StyleGrid(dgvPurchases);
            page.Controls.Add(dgvPurchases);
            page.Controls.Add(filters);
            return page;
        }

        private TabPage CreateLedgerTab(string title, DataGridView grid)
        {
            TabPage page = new TabPage(title);
            grid.Dock = DockStyle.Fill;
            FormStyler.StyleGrid(grid);
            page.Controls.Add(grid);
            return page;
        }

        private Panel CreateDateFilterPanel(DateTimePicker fromPicker, DateTimePicker toPicker, EventHandler clickHandler)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.White
            };

            fromPicker.Left = 18;
            fromPicker.Top = 15;
            fromPicker.Width = 130;
            fromPicker.Value = DateTime.Today.AddMonths(-1);

            toPicker.Left = 160;
            toPicker.Top = 15;
            toPicker.Width = 130;
            toPicker.Value = DateTime.Today;

            Button button = new Button
            {
                Text = "Load",
                Left = 305,
                Top = 14,
                Width = 85,
                Height = 32
            };
            button.Click += clickHandler;

            panel.Controls.Add(fromPicker);
            panel.Controls.Add(toPicker);
            panel.Controls.Add(button);
            return panel;
        }

        private void ReportsForm_Load(object? sender, EventArgs e)
        {
            LoadAllReports();
        }

        private void LoadAllReports()
        {
            try
            {
                ReportDAL dal = new ReportDAL();
                FormStyler.BindGrid(dgvSales, dal.GetSalesReport(dtpSalesFrom.Value, dtpSalesTo.Value));
                FormStyler.BindGrid(dgvPurchases, dal.GetPurchaseReport(dtpPurchasesFrom.Value, dtpPurchasesTo.Value));
                FormStyler.BindGrid(dgvCustomerLedger, dal.GetCustomerLedgerReport());
                FormStyler.BindGrid(dgvVendorLedger, dal.GetVendorLedgerReport());
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }

        private void btnLoadSales_Click(object? sender, EventArgs e)
        {
            try
            {
                FormStyler.BindGrid(dgvSales, new ReportDAL().GetSalesReport(dtpSalesFrom.Value, dtpSalesTo.Value));
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }

        private void btnLoadPurchases_Click(object? sender, EventArgs e)
        {
            try
            {
                FormStyler.BindGrid(dgvPurchases, new ReportDAL().GetPurchaseReport(dtpPurchasesFrom.Value, dtpPurchasesTo.Value));
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }
    }
}
