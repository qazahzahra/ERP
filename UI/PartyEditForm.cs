using WholesaleRetailERP.Models;

namespace wholesaleERP.UI
{
    public class PartyEditForm : Form
    {
        private readonly TextBox txtName = new TextBox();
        private readonly TextBox txtPhone = new TextBox();
        private readonly TextBox txtEmail = new TextBox();
        private readonly TextBox txtAddress = new TextBox();
        private readonly Button btnSave = new Button();
        private readonly Button btnCancel = new Button();
        private readonly string entityTitle;

        public Customer CustomerData { get; private set; } = new Customer();
        public Vendor VendorData { get; private set; } = new Vendor();
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool IsCustomerMode { get; set; } = true;

        public PartyEditForm(string title)
        {
            entityTitle = title;
            BuildUi();
        }

        private void BuildUi()
        {
            Text = entityTitle;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(420, 310);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            AddField("Name", txtName, 20);
            AddField("Phone", txtPhone, 80);
            AddField("Email", txtEmail, 140);
            AddField("Address", txtAddress, 200);

            txtAddress.Height = 55;
            txtAddress.Multiline = true;

            btnSave.Text = "Save";
            btnSave.Left = 210;
            btnSave.Top = 260;
            btnSave.Width = 90;
            btnSave.Click += btnSave_Click;

            btnCancel.Text = "Cancel";
            btnCancel.Left = 310;
            btnCancel.Top = 260;
            btnCancel.Width = 90;
            btnCancel.Click += (s, e) => Close();

            Controls.Add(btnSave);
            Controls.Add(btnCancel);
        }

        private void AddField(string caption, TextBox textBox, int top)
        {
            Label label = new Label
            {
                Text = caption,
                Left = 20,
                Top = top,
                Width = 120
            };

            textBox.Left = 150;
            textBox.Top = top - 3;
            textBox.Width = 250;

            Controls.Add(label);
            Controls.Add(textBox);
        }

        public void LoadCustomer(Customer customer)
        {
            IsCustomerMode = true;
            CustomerData = customer;
            FillCommonFields(customer.Name, customer.Phone, customer.Email, customer.Address);
        }

        public void LoadVendor(Vendor vendor)
        {
            IsCustomerMode = false;
            VendorData = vendor;
            FillCommonFields(vendor.Name, vendor.Phone, vendor.Email, vendor.Address);
        }

        private void FillCommonFields(string name, string phone, string email, string address)
        {
            txtName.Text = name;
            txtPhone.Text = phone;
            txtEmail.Text = email;
            txtAddress.Text = address;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required.");
                return;
            }

            if (IsCustomerMode)
            {
                CustomerData.Name = txtName.Text.Trim();
                CustomerData.Phone = txtPhone.Text.Trim();
                CustomerData.Email = txtEmail.Text.Trim();
                CustomerData.Address = txtAddress.Text.Trim();
            }
            else
            {
                VendorData.Name = txtName.Text.Trim();
                VendorData.Phone = txtPhone.Text.Trim();
                VendorData.Email = txtEmail.Text.Trim();
                VendorData.Address = txtAddress.Text.Trim();
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
