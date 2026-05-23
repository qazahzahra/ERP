using System.Data;
using WholesaleRetailERP.DAL;
using WholesaleRetailERP.Models;

namespace wholesaleERP.UI
{
    public class SaleEntryForm : Form
    {
        private readonly User currentUser;
        private readonly ComboBox cmbCustomer = new ComboBox();
        private readonly TextBox txtInvoiceNo = new TextBox();
        private readonly DateTimePicker dtpSaleDate = new DateTimePicker();
        private readonly ComboBox cmbProduct = new ComboBox();
        private readonly TextBox txtQty = new TextBox();
        private readonly TextBox txtUnitPrice = new TextBox();
        private readonly TextBox txtDiscount = new TextBox();
        private readonly TextBox txtPaid = new TextBox();
        private readonly TextBox txtNotes = new TextBox();
        private readonly Label lblGrandTotal = new Label();
        private readonly DataGridView dgvItems = new DataGridView();
        private readonly DataTable itemsTable = new DataTable();

        public bool IsSaved { get; private set; }

        public SaleEntryForm(User user)
        {
            currentUser = user;
            BuildUi();
            Load += SaleEntryForm_Load;
        }

        private void BuildUi()
        {
            Text = "New Sale";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(900, 620);

            Panel top = new Panel
            {
                Dock = DockStyle.Top,
                Height = 180
            };

            AddLabel(top, "Invoice No", 20, 20);
            AddTextBox(top, txtInvoiceNo, 130, 17, 180, true);
            AddLabel(top, "Customer", 340, 20);
            AddCombo(top, cmbCustomer, 450, 17, 200);
            AddLabel(top, "Sale Date", 680, 20);
            dtpSaleDate.Left = 770;
            dtpSaleDate.Top = 17;
            dtpSaleDate.Width = 110;
            top.Controls.Add(dtpSaleDate);

            AddLabel(top, "Product", 20, 70);
            AddCombo(top, cmbProduct, 130, 67, 250);
            cmbProduct.SelectedIndexChanged += cmbProduct_SelectedIndexChanged;
            AddLabel(top, "Qty", 400, 70);
            AddTextBox(top, txtQty, 440, 67, 80);
            AddLabel(top, "Unit Price", 540, 70);
            AddTextBox(top, txtUnitPrice, 620, 67, 100);

            Button btnAddItem = new Button
            {
                Text = "Add Item",
                Left = 740,
                Top = 66,
                Width = 100
            };
            btnAddItem.Click += btnAddItem_Click;
            top.Controls.Add(btnAddItem);

            AddLabel(top, "Discount", 20, 120);
            AddTextBox(top, txtDiscount, 130, 117, 100);
            txtDiscount.TextChanged += TotalsChanged;
            AddLabel(top, "Paid", 250, 120);
            AddTextBox(top, txtPaid, 310, 117, 100);
            txtPaid.TextChanged += TotalsChanged;
            AddLabel(top, "Notes", 430, 120);
            txtNotes.Left = 490;
            txtNotes.Top = 117;
            txtNotes.Width = 250;
            top.Controls.Add(txtNotes);

            lblGrandTotal.Left = 760;
            lblGrandTotal.Top = 120;
            lblGrandTotal.Width = 120;
            lblGrandTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGrandTotal.Text = "Total: 0.00";
            top.Controls.Add(lblGrandTotal);

            itemsTable.Columns.Add("ProductID", typeof(int));
            itemsTable.Columns.Add("ProductName", typeof(string));
            itemsTable.Columns.Add("Quantity", typeof(int));
            itemsTable.Columns.Add("UnitPrice", typeof(decimal));
            itemsTable.Columns.Add("TotalPrice", typeof(decimal));

            dgvItems.Dock = DockStyle.Fill;
            FormStyler.StyleGrid(dgvItems);
            dgvItems.DataSource = itemsTable;

            Panel bottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60
            };

            Button btnRemove = new Button
            {
                Text = "Remove Item",
                Left = 15,
                Top = 15,
                Width = 110
            };
            btnRemove.Click += btnRemove_Click;

            Button btnSave = new Button
            {
                Text = "Save Sale",
                Left = 690,
                Top = 15,
                Width = 90
            };
            btnSave.Click += btnSave_Click;

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Left = 790,
                Top = 15,
                Width = 80
            };
            btnCancel.Click += (s, e) => Close();

            bottom.Controls.Add(btnRemove);
            bottom.Controls.Add(btnSave);
            bottom.Controls.Add(btnCancel);

            Controls.Add(dgvItems);
            Controls.Add(bottom);
            Controls.Add(top);
        }

        private void AddLabel(Control parent, string text, int left, int top)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                Left = left,
                Top = top,
                Width = 90
            });
        }

        private void AddTextBox(Control parent, TextBox textBox, int left, int top, int width, bool readOnly = false)
        {
            textBox.Left = left;
            textBox.Top = top;
            textBox.Width = width;
            textBox.ReadOnly = readOnly;
            parent.Controls.Add(textBox);
        }

        private void AddCombo(Control parent, ComboBox combo, int left, int top, int width)
        {
            combo.Left = left;
            combo.Top = top;
            combo.Width = width;
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            parent.Controls.Add(combo);
        }

        private void SaleEntryForm_Load(object? sender, EventArgs e)
        {
            SaleDAL saleDal = new SaleDAL();
            ProductDAL productDal = new ProductDAL();
            CustomerDAL customerDal = new CustomerDAL();

            txtInvoiceNo.Text = saleDal.GenerateInvoiceNo();
            cmbProduct.DataSource = productDal.GetLookupItems();
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember = "Id";

            cmbCustomer.DataSource = customerDal.GetLookupItems();
            cmbCustomer.DisplayMember = "Name";
            cmbCustomer.ValueMember = "Id";

            txtUnitPrice.Text = string.Empty;
        }

        private void cmbProduct_SelectedIndexChanged(object? sender, EventArgs e)
        {
            txtUnitPrice.Clear();
        }

        private void btnAddItem_Click(object? sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue == null)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            if (!int.TryParse(txtQty.Text.Trim(), out int qty) || qty <= 0)
            {
                MessageBox.Show("Enter a valid quantity.");
                return;
            }

            if (!decimal.TryParse(txtUnitPrice.Text.Trim(), out decimal unitPrice) || unitPrice < 0)
            {
                MessageBox.Show("Enter a valid unit price.");
                return;
            }

            LookupItem? selectedProduct = cmbProduct.SelectedItem as LookupItem;
            if (selectedProduct == null)
            {
                MessageBox.Show("Please select a valid product.");
                return;
            }

            string productName = selectedProduct.Name;
            decimal total = qty * unitPrice;
            itemsTable.Rows.Add(Convert.ToInt32(cmbProduct.SelectedValue), productName, qty, unitPrice, total);

            txtQty.Clear();
            RefreshTotals();
        }

        private void btnRemove_Click(object? sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count == 0)
            {
                return;
            }

            dgvItems.Rows.RemoveAt(dgvItems.SelectedRows[0].Index);
            RefreshTotals();
        }

        private void TotalsChanged(object? sender, EventArgs e)
        {
            RefreshTotals();
        }

        private void RefreshTotals()
        {
            decimal subTotal = 0;
            foreach (DataRow row in itemsTable.Rows)
            {
                subTotal += Convert.ToDecimal(row["TotalPrice"]);
            }

            decimal discount = FormStyler.ParseDecimal(txtDiscount.Text);
            decimal grandTotal = subTotal - discount;
            lblGrandTotal.Text = $"Total: {grandTotal:0.00}";
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (cmbCustomer.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            if (itemsTable.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one item.");
                return;
            }

            decimal subTotal = 0;
            List<SaleItem> items = new List<SaleItem>();

            foreach (DataRow row in itemsTable.Rows)
            {
                SaleItem item = new SaleItem
                {
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    ProductName = row["ProductName"].ToString() ?? string.Empty,
                    Quantity = Convert.ToInt32(row["Quantity"]),
                    UnitPrice = Convert.ToDecimal(row["UnitPrice"]),
                    TotalPrice = Convert.ToDecimal(row["TotalPrice"])
                };

                subTotal += item.TotalPrice;
                items.Add(item);
            }

            decimal discount = FormStyler.ParseDecimal(txtDiscount.Text);
            decimal paid = FormStyler.ParseDecimal(txtPaid.Text);
            decimal grandTotal = subTotal - discount;

            Sale sale = new Sale
            {
                InvoiceNo = txtInvoiceNo.Text.Trim(),
                CustomerID = Convert.ToInt32(cmbCustomer.SelectedValue),
                TransactionDate = dtpSaleDate.Value,
                SubTotal = subTotal,
                DiscountAmount = discount,
                GrandTotal = grandTotal,
                PaidAmount = paid,
                RemainingAmount = grandTotal - paid,
                PaymentStatus = grandTotal <= paid ? "Paid" : paid > 0 ? "Partial" : "Pending",
                UserID = currentUser.UserID,
                Notes = txtNotes.Text.Trim(),
                Items = items
            };

            try
            {
                new SaleDAL().Create(sale);
                IsSaved = true;
                MessageBox.Show("Sale saved successfully.");
                Close();
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }
    }
}
