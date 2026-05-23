using WholesaleRetailERP.DAL;
using WholesaleRetailERP.Models;

namespace wholesaleERP.UI
{
    public class OverviewForm : Form
    {
        private readonly Label lblProducts = new Label();
        private readonly Label lblCategories = new Label();
        private readonly Label lblCustomers = new Label();
        private readonly Label lblVendors = new Label();
        private readonly Label lblSales = new Label();
        private readonly Label lblPurchases = new Label();
        private readonly Label lblReceivable = new Label();
        private readonly Label lblPayable = new Label();
        private readonly Label lblStockUnits = new Label();
        private readonly FlowLayoutPanel cardsPanel = new FlowLayoutPanel();

        public OverviewForm()
        {
            BuildUi();
            Load += OverviewForm_Load;
        }

        private void BuildUi()
        {
            BackColor = Color.FromArgb(244, 247, 252);

            Panel heroPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 150,
                BackColor = Color.FromArgb(17, 37, 66),
                Padding = new Padding(28, 22, 28, 22)
            };

            Label lblHeroTitle = new Label
            {
                Text = "Wholesale Retail ERP Overview",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                AutoSize = true,
                Left = 28,
                Top = 22
            };

            Label lblHeroText = new Label
            {
                Text = "Products, parties, purchases, sales, balances and stock are connected here so you can review the business quickly.",
                ForeColor = Color.FromArgb(213, 225, 240),
                Font = new Font("Segoe UI", 11F),
                Width = 760,
                Height = 60,
                Left = 30,
                Top = 70
            };

            heroPanel.Controls.Add(lblHeroTitle);
            heroPanel.Controls.Add(lblHeroText);

            cardsPanel.Dock = DockStyle.Fill;
            cardsPanel.Padding = new Padding(18);
            cardsPanel.AutoScroll = true;
            cardsPanel.WrapContents = true;

            Controls.Add(cardsPanel);
            Controls.Add(heroPanel);

            AddCard("Products", "Registered items", lblProducts, Color.FromArgb(0, 120, 215));
            AddCard("Categories", "Product grouping", lblCategories, Color.FromArgb(88, 86, 214));
            AddCard("Customers", "Buying parties", lblCustomers, Color.FromArgb(33, 150, 83));
            AddCard("Vendors", "Supplying parties", lblVendors, Color.FromArgb(245, 124, 0));
            AddCard("Total Sales", "Revenue booked", lblSales, Color.FromArgb(46, 125, 50));
            AddCard("Total Purchases", "Inventory bought", lblPurchases, Color.FromArgb(156, 39, 176));
            AddCard("Customer Balance", "Receivable amount", lblReceivable, Color.FromArgb(2, 136, 209));
            AddCard("Vendor Balance", "Payable amount", lblPayable, Color.FromArgb(194, 24, 91));
            AddCard("Stock Units", "Current quantity in hand", lblStockUnits, Color.FromArgb(84, 110, 122));
        }

        private void AddCard(string title, string subtitle, Label valueLabel, Color accentColor)
        {
            Panel card = new Panel
            {
                Width = 290,
                Height = 150,
                Margin = new Padding(12),
                BackColor = Color.White
            };

            Panel accent = new Panel
            {
                Width = 8,
                Height = 150,
                Dock = DockStyle.Left,
                BackColor = accentColor
            };

            Label titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(32, 43, 56),
                Left = 24,
                Top = 20,
                Width = 220
            };

            Label subtitleLabel = new Label
            {
                Text = subtitle,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(113, 128, 150),
                Left = 24,
                Top = 48,
                Width = 220
            };

            valueLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            valueLabel.ForeColor = accentColor;
            valueLabel.Left = 24;
            valueLabel.Top = 82;
            valueLabel.Width = 240;
            valueLabel.Text = "0";

            card.Controls.Add(accent);
            card.Controls.Add(titleLabel);
            card.Controls.Add(subtitleLabel);
            card.Controls.Add(valueLabel);
            cardsPanel.Controls.Add(card);
        }

        private void OverviewForm_Load(object? sender, EventArgs e)
        {
            RefreshStats();
        }

        public void RefreshStats()
        {
            try
            {
                DashboardStats stats = new DashboardDAL().GetStats();
                lblProducts.Text = stats.ProductCount.ToString();
                lblCategories.Text = stats.CategoryCount.ToString();
                lblCustomers.Text = stats.CustomerCount.ToString();
                lblVendors.Text = stats.VendorCount.ToString();
                lblSales.Text = stats.TotalSalesAmount.ToString("0.00");
                lblPurchases.Text = stats.TotalPurchaseAmount.ToString("0.00");
                lblReceivable.Text = stats.CustomerReceivable.ToString("0.00");
                lblPayable.Text = stats.VendorPayable.ToString("0.00");
                lblStockUnits.Text = stats.TotalStockUnits.ToString();
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }
    }
}
