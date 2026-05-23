using WholesaleRetailERP.Models;

namespace wholesaleERP.UI
{
    public class PaymentEntryForm : Form
    {
        private readonly Label lblParty = new Label();
        private readonly ComboBox cmbParty = new ComboBox();
        private readonly ComboBox cmbReference = new ComboBox();
        private readonly DateTimePicker dtpDate = new DateTimePicker();
        private readonly TextBox txtAmount = new TextBox();
        private readonly TextBox txtMethod = new TextBox();
        private readonly TextBox txtNotes = new TextBox();

        public Payment PaymentData { get; private set; } = new Payment();
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string PartyLabel { get; set; } = "Party";

        public PaymentEntryForm()
        {
            BuildUi();
        }

        private void BuildUi()
        {
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(430, 320);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Text = "Payment";

            lblParty.Text = "Party";
            lblParty.Left = 20;
            lblParty.Top = 20;
            lblParty.Width = 120;
            Controls.Add(lblParty);
            cmbParty.Left = 150;
            cmbParty.Top = 17;
            cmbParty.Width = 250;
            cmbParty.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParty.SelectedIndexChanged += cmbParty_SelectedIndexChanged;

            AddLabel("Reference", 60);
            cmbReference.Left = 150;
            cmbReference.Top = 57;
            cmbReference.Width = 250;
            cmbReference.DropDownStyle = ComboBoxStyle.DropDownList;

            AddLabel("Date", 100);
            dtpDate.Left = 150;
            dtpDate.Top = 97;
            dtpDate.Width = 250;

            AddLabel("Amount", 140);
            txtAmount.Left = 150;
            txtAmount.Top = 137;
            txtAmount.Width = 250;

            AddLabel("Method", 180);
            txtMethod.Left = 150;
            txtMethod.Top = 177;
            txtMethod.Width = 250;

            AddLabel("Notes", 220);
            txtNotes.Left = 150;
            txtNotes.Top = 217;
            txtNotes.Width = 250;
            txtNotes.Height = 50;
            txtNotes.Multiline = true;

            Button btnSave = new Button
            {
                Text = "Save",
                Left = 230,
                Top = 280,
                Width = 80
            };
            btnSave.Click += btnSave_Click;

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Left = 320,
                Top = 280,
                Width = 80
            };
            btnCancel.Click += (s, e) => Close();

            Controls.Add(cmbParty);
            Controls.Add(cmbReference);
            Controls.Add(dtpDate);
            Controls.Add(txtAmount);
            Controls.Add(txtMethod);
            Controls.Add(txtNotes);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
        }

        private void AddLabel(string text, int top)
        {
            Label label = new Label
            {
                Text = text,
                Left = 20,
                Top = top,
                Width = 120
            };
            Controls.Add(label);
        }

        public void LoadPartyItems(List<LookupItem> items, string partyLabelText)
        {
            PartyLabel = partyLabelText;
            lblParty.Text = partyLabelText;
            cmbParty.DataSource = items;
            cmbParty.DisplayMember = "Name";
            cmbParty.ValueMember = "Id";
        }

        public void SetReferenceItems(List<LookupItem> items)
        {
            List<LookupItem> finalItems = new List<LookupItem>
            {
                new LookupItem { Id = 0, Name = "General Ledger Payment" }
            };
            finalItems.AddRange(items);

            cmbReference.DataSource = null;
            cmbReference.DataSource = finalItems;
            cmbReference.DisplayMember = "Name";
            cmbReference.ValueMember = "Id";
        }

        public event EventHandler? PartySelectionChanged;

        private void cmbParty_SelectedIndexChanged(object? sender, EventArgs e)
        {
            PartySelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        public int SelectedPartyId
        {
            get
            {
                return cmbParty.SelectedValue == null ? 0 : Convert.ToInt32(cmbParty.SelectedValue);
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (cmbParty.SelectedValue == null)
            {
                MessageBox.Show($"Please select a {PartyLabel.ToLower()}.");
                return;
            }

            if (!decimal.TryParse(txtAmount.Text.Trim(), out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount.");
                return;
            }

            PaymentData.PartyID = Convert.ToInt32(cmbParty.SelectedValue);
            PaymentData.ReferenceID = cmbReference.SelectedValue == null ? 0 : Convert.ToInt32(cmbReference.SelectedValue);
            PaymentData.PaymentDate = dtpDate.Value;
            PaymentData.Amount = amount;
            PaymentData.PaymentMethod = txtMethod.Text.Trim();
            PaymentData.Notes = txtNotes.Text.Trim();

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
