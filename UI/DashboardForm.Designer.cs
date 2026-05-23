namespace wholesaleERP.UI
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelSidebar;
        private Panel panelTop;
        private Panel pnlContent;
        private Label lblTitle;
        private Label lblUserInfo;
        private Label lblContentTitle;
        private Button btnOverview;
        private Button btnProducts;
        private Button btnStock;
        private Button btnCategories;
        private Button btnCustomers;
        private Button btnVendors;
        private Button btnPurchases;
        private Button btnSales;
        private Button btnReports;
        private Button btnCustomerPayments;
        private Button btnVendorPayments;
        private Button btnUsers;
        private Button btnLogout;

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
            panelSidebar = new Panel();
            panelTop = new Panel();
            pnlContent = new Panel();
            lblTitle = new Label();
            lblUserInfo = new Label();
            lblContentTitle = new Label();
            btnOverview = CreateSidebarButton("Overview", btnOverview_Click);
            btnProducts = CreateSidebarButton("Products", BtnProducts_Click);
            btnStock = CreateSidebarButton("Stock", BtnStock_Click);
            btnCategories = CreateSidebarButton("Categories", BtnCategories_Click);
            btnCustomers = CreateSidebarButton("Customers", BtnCustomers_Click);
            btnVendors = CreateSidebarButton("Vendors", BtnVendors_Click);
            btnPurchases = CreateSidebarButton("Purchases", BtnPurchases_Click);
            btnSales = CreateSidebarButton("Sales", BtnSales_Click);
            btnReports = CreateSidebarButton("Reports", BtnReports_Click);
            btnCustomerPayments = CreateSidebarButton("Customer Payments", BtnCustomerPayments_Click);
            btnVendorPayments = CreateSidebarButton("Vendor Payments", BtnVendorPayments_Click);
            btnUsers = CreateSidebarButton("Users", BtnUsers_Click);
            btnLogout = CreateSidebarButton("Logout", BtnLogout_Click);

            SuspendLayout();

            panelSidebar.BackColor = Color.FromArgb(17, 37, 66);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Width = 245;

            int top = 20;
            panelSidebar.Controls.Add(CreateLogoLabel());

            AddSidebarButton(btnOverview, ref top);
            AddSidebarButton(btnProducts, ref top);
            AddSidebarButton(btnStock, ref top);
            AddSidebarButton(btnCategories, ref top);
            AddSidebarButton(btnCustomers, ref top);
            AddSidebarButton(btnVendors, ref top);
            AddSidebarButton(btnPurchases, ref top);
            AddSidebarButton(btnSales, ref top);
            AddSidebarButton(btnReports, ref top);
            AddSidebarButton(btnCustomerPayments, ref top);
            AddSidebarButton(btnVendorPayments, ref top);
            AddSidebarButton(btnUsers, ref top);

            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.Height = 44;
            btnLogout.BackColor = Color.FromArgb(176, 46, 64);
            panelSidebar.Controls.Add(btnLogout);

            panelTop.BackColor = Color.White;
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 78;

            lblTitle.Text = "Wholesale Retail ERP";
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(25, 40, 64);
            lblTitle.Left = 22;
            lblTitle.Top = 18;
            lblTitle.AutoSize = true;

            lblUserInfo.AutoSize = true;
            lblUserInfo.Top = 28;
            lblUserInfo.Left = 720;
            lblUserInfo.Font = new Font("Segoe UI", 10F);
            lblUserInfo.ForeColor = Color.FromArgb(90, 103, 122);

            panelTop.Controls.Add(lblTitle);
            panelTop.Controls.Add(lblUserInfo);

            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BackColor = Color.FromArgb(244, 247, 252);

            lblContentTitle.Text = "Dashboard Overview";
            lblContentTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblContentTitle.AutoSize = true;
            lblContentTitle.Left = 22;
            lblContentTitle.Top = 16;

            Controls.Add(pnlContent);
            Controls.Add(panelTop);
            Controls.Add(panelSidebar);

            ClientSize = new Size(1280, 760);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Wholesale ERP Dashboard";
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
        }

        private Label CreateLogoLabel()
        {
            return new Label
            {
                Text = "Wholesale ERP",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                Left = 22,
                Top = 24,
                Width = 190
            };
        }

        private Button CreateSidebarButton(string text, EventHandler clickHandler)
        {
            Button button = new Button
            {
                Text = text,
                Width = 245,
                Height = 42,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(17, 37, 66),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(22, 0, 0, 0),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += clickHandler;
            return button;
        }

        private void AddSidebarButton(Button button, ref int top)
        {
            button.Left = 0;
            button.Top = top + 52;
            top += 42;
            panelSidebar.Controls.Add(button);
        }
    }
}
