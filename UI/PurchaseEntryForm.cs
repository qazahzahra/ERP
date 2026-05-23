using System.Data;
using WholesaleRetailERP.DAL;
using WholesaleRetailERP.Models;

namespace wholesaleERP.UI
{
    public class PurchaseEntryForm : Form
    {
        private readonly User currentUser;
        private readonly ComboBox cmbVendor = new ComboBox();
        private readonly TextBox txtInvoiceNo = new TextBox();
        private readonly DateTimePicker dtpPurchaseDate = new DateTimePicker();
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

        public PurchaseEntryForm(User user)
        {
            currentUser = user;
            BuildUi();
            Load += PurchaseEntryForm_Load;
        }

        private void BuildUi()
        {
            Text = "New Purchase";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(900, 620);

            Panel top = new Panel
            {
                Dock = DockStyle.Top,
                Height = 180
            };

            AddLabel(top, "Invoice No", 20, 20);
            AddTextBox(top, txtInvoiceNo, 130, 17, 180, true);
            AddLabel(top, "Vendor", 340, 20);
            AddCombo(top, cmbVendor, 450, 17, 200);
            AddLabel(top, "Purchase Date", 660, 20);
            dtpPurchaseDate.Left = 770;
            dtpPurchaseDate.Top = 17;
            dtpPurchaseDate.Width = 110;
            top.Controls.Add(dtpPurchaseDate);

            AddLabel(top, "Product", 20, 70);
            AddCombo(top, cmbProduct, 130, 67, 250);
            cmbProduct.SelectedIndexChanged += cmbProduct_SelectedIndexChanged;
            AddLabel(top, "Qty", 400, 70);
            AddTextBox(top, txtQty, 440, 67, 80);
            AddLabel(top, "Unit Cost", 540, 70);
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
                Text = "Save Purchase",
                Left = 670,
                Top = 15,
                Width = 110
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
                Width = 100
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

        private void PurchaseEntryForm_Load(object? sender, EventArgs e)
        {
            PurchaseDAL purchaseDal = new PurchaseDAL();
            ProductDAL productDal = new ProductDAL();
            VendorDAL vendorDal = new VendorDAL();

            txtInvoiceNo.Text = purchaseDal.GenerateInvoiceNo();
            cmbProduct.DataSource = productDal.GetLookupItems();
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember = "Id";

            cmbVendor.DataSource = vendorDal.GetLookupItems();
            cmbVendor.DisplayMember = "Name";
            cmbVendor.ValueMember = "Id";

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
                MessageBox.Show("Enter a valid unit cost.");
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
            if (cmbVendor.SelectedValue == null)
            {
                MessageBox.Show("Please select a vendor.");
                return;
            }

            if (itemsTable.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one item.");
                return;
            }

            decimal subTotal = 0;
            List<PurchaseItem> items = new List<PurchaseItem>();

            foreach (DataRow row in itemsTable.Rows)
            {
                PurchaseItem item = new PurchaseItem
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

            Purchase purchase = new Purchase
            {
                PurchaseInvoiceNo = txtInvoiceNo.Text.Trim(),
                VendorID = Convert.ToInt32(cmbVendor.SelectedValue),
                TransactionDate = dtpPurchaseDate.Value,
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
                new PurchaseDAL().Create(purchase);
                IsSaved = true;
                MessageBox.Show("Purchase saved successfully.");
                Close();
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }
    }
}
