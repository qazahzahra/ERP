using System.Data;
using WholesaleRetailERP.DAL;

namespace wholesaleERP.UI
{
    public class CustomerPaymentForm : Form
    {
        private readonly DataGridView dgvPayments = new DataGridView();

        public CustomerPaymentForm()
        {
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Customer Payments";
            BackColor = Color.FromArgb(250, 250, 250);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(0, 120, 215)
            };

            header.Controls.Add(new Label
            {
                Text = "Customer Payments",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Left = 15,
                Top = 12
            });

            dgvPayments.Dock = DockStyle.Fill;
            FormStyler.StyleGrid(dgvPayments);

            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            Button btnAdd = new Button
            {
                Text = "Add Payment",
                Left = 15,
                Top = 16,
                Width = 120,
                Height = 34,
                BackColor = Color.FromArgb(0, 150, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += btnAdd_Click;

            Button btnRefresh = new Button
            {
                Text = "Refresh",
                Left = 145,
                Top = 16,
                Width = 100,
                Height = 34
            };
            btnRefresh.Click += (s, e) => RefreshGrid();

            Button btnDelete = new Button
            {
                Text = "Delete",
                Left = 255,
                Top = 16,
                Width = 100,
                Height = 34,
                BackColor = Color.FromArgb(200, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += btnDelete_Click;

            footer.Controls.Add(btnAdd);
            footer.Controls.Add(btnRefresh);
            footer.Controls.Add(btnDelete);

            Controls.Add(dgvPayments);
            Controls.Add(footer);
            Controls.Add(header);
            Load += (s, e) => RefreshGrid();
        }

        private void RefreshGrid()
        {
            try
            {
                DataTable table = new PaymentDAL().ListCustomerPayments();
                FormStyler.BindGrid(dgvPayments, table);
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                CustomerDAL customerDal = new CustomerDAL();
                SaleDAL saleDal = new SaleDAL();

                using PaymentEntryForm form = new PaymentEntryForm();
                form.Text = "Customer Payment";
                form.LoadPartyItems(customerDal.GetLookupItems(), "Customer");
                form.SetReferenceItems(new List<WholesaleRetailERP.Models.LookupItem>());
                form.PartySelectionChanged += (s, ev) =>
                {
                    form.SetReferenceItems(saleDal.GetOpenSaleLookupByCustomer(form.SelectedPartyId));
                };

                if (form.SelectedPartyId > 0)
                {
                    form.SetReferenceItems(saleDal.GetOpenSaleLookupByCustomer(form.SelectedPartyId));
                }

                if (form.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                new PaymentDAL().AddCustomerPayment(form.PaymentData);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a payment first.");
                return;
            }

            int paymentId = Convert.ToInt32(dgvPayments.SelectedRows[0].Cells["PaymentID"].Value);
            if (MessageBox.Show("Delete selected payment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                new PaymentDAL().DeleteCustomerPayment(paymentId);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }
    }
}
