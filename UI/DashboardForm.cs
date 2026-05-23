using WholesaleRetailERP.Models;

namespace wholesaleERP.UI
{
    public partial class DashboardForm : Form
    {
        private readonly User currentUser;
        private readonly OverviewForm overviewForm;
        private readonly ProductForm productForm;
        private readonly PurchaseForm purchaseForm;
        private readonly SaleForm saleForm;
        private readonly StockForm stockForm;
        private readonly ReportsForm reportsForm;
        private readonly UserAccountForm userForm;
        private readonly CategoryForm categoryForm;
        private readonly CustomerForm customerForm;
        private readonly VendorForm vendorForm;
        private readonly CustomerPaymentForm customerPaymentForm;
        private readonly VendorPaymentForm vendorPaymentForm;

        public DashboardForm() : this(new User
        {
            UserID = 1,
            FullName = "Admin",
            Username = "admin",
            Role = "Admin"
        })
        {
        }

        public DashboardForm(User user)
        {
            currentUser = user;
            InitializeComponent();

            overviewForm = CreateChildForm(new OverviewForm());
            productForm = CreateChildForm(new ProductForm());
            stockForm = CreateChildForm(new StockForm());
            purchaseForm = CreateChildForm(new PurchaseForm(currentUser));
            saleForm = CreateChildForm(new SaleForm(currentUser));
            reportsForm = CreateChildForm(new ReportsForm());
            userForm = CreateChildForm(new UserAccountForm());
            categoryForm = CreateChildForm(new CategoryForm());
            customerForm = CreateChildForm(new CustomerForm());
            vendorForm = CreateChildForm(new VendorForm());
            customerPaymentForm = CreateChildForm(new CustomerPaymentForm());
            vendorPaymentForm = CreateChildForm(new VendorPaymentForm());

            lblUserInfo.Text = $"Welcome {currentUser.FullName} ({currentUser.Role})";
            ShowForm(overviewForm, "Dashboard Overview");
        }

        private T CreateChildForm<T>(T form) where T : Form
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            return form;
        }

        private void ShowForm(Form formToShow, string title)
        {
            pnlContent.Controls.Clear();
            lblContentTitle.Text = title;
            pnlContent.Controls.Add(formToShow);
            pnlContent.Controls.Add(lblContentTitle);
            formToShow.BringToFront();
            lblContentTitle.BringToFront();
            formToShow.Show();
        }

        private void btnOverview_Click(object sender, EventArgs e)
        {
            overviewForm.RefreshStats();
            ShowForm(overviewForm, "Dashboard Overview");
        }

        private void BtnProducts_Click(object sender, EventArgs e)
        {
            ShowForm(productForm, "Products");
        }

        private void BtnStock_Click(object sender, EventArgs e)
        {
            ShowForm(stockForm, "Stock");
        }

        private void BtnCategories_Click(object sender, EventArgs e)
        {
            ShowForm(categoryForm, "Categories");
        }

        private void BtnCustomers_Click(object sender, EventArgs e)
        {
            ShowForm(customerForm, "Customers");
        }

        private void BtnVendors_Click(object sender, EventArgs e)
        {
            ShowForm(vendorForm, "Vendors");
        }

        private void BtnPurchases_Click(object sender, EventArgs e)
        {
            ShowForm(purchaseForm, "Purchases");
        }

        private void BtnSales_Click(object sender, EventArgs e)
        {
            ShowForm(saleForm, "Sales");
        }

        private void BtnReports_Click(object sender, EventArgs e)
        {
            ShowForm(reportsForm, "Reports");
        }

        private void BtnCustomerPayments_Click(object sender, EventArgs e)
        {
            ShowForm(customerPaymentForm, "Customer Payments");
        }

        private void BtnVendorPayments_Click(object sender, EventArgs e)
        {
            ShowForm(vendorPaymentForm, "Vendor Payments");
        }

        private void BtnUsers_Click(object sender, EventArgs e)
        {
            ShowForm(userForm, "Users");
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            if (Owner != null)
            {
                Owner.Show();
            }

            Close();
        }
    }
}
