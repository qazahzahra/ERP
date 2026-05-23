namespace wholesaleERP.UI
{
    partial class AddEditProductForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblName;
        private TextBox txtName;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private Label lblUnit;
        private TextBox txtUnit;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblCurrentStock;
        private Label lblCurrentStockValue;
        private Button btnSave;
        private Button btnCancel;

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
            lblName = new Label();
            txtName = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblUnit = new Label();
            txtUnit = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblCurrentStock = new Label();
            lblCurrentStockValue = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();

            BuildField(lblName, "Product Name", 20, 20);
            BuildTextBox(txtName, 170, 17, 250);
            BuildField(lblCategory, "Category", 20, 60);
            cmbCategory.Left = 170;
            cmbCategory.Top = 57;
            cmbCategory.Width = 250;
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            BuildField(lblBarcode, "Barcode", 20, 100);
            BuildTextBox(txtBarcode, 170, 97, 250);
            BuildField(lblUnit, "Unit", 20, 140);
            BuildTextBox(txtUnit, 170, 137, 110);
            BuildField(lblCurrentStock, "Current Stock", 20, 180);
            lblCurrentStockValue.Left = 170;
            lblCurrentStockValue.Top = 180;
            lblCurrentStockValue.Width = 120;
            lblCurrentStockValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCurrentStockValue.Text = "0";
            BuildField(lblDescription, "Description", 20, 220);
            txtDescription.Left = 170;
            txtDescription.Top = 217;
            txtDescription.Width = 250;
            txtDescription.Height = 70;
            txtDescription.Multiline = true;

            btnSave.Text = "Save";
            btnSave.Left = 250;
            btnSave.Top = 320;
            btnSave.Width = 80;
            btnSave.Click += btnSave_Click;

            btnCancel.Text = "Cancel";
            btnCancel.Left = 340;
            btnCancel.Top = 320;
            btnCancel.Width = 80;
            btnCancel.Click += btnCancel_Click;

            Controls.AddRange(new Control[]
            {
                lblName, txtName, lblCategory, cmbCategory, lblBarcode, txtBarcode,
                lblUnit, txtUnit, lblCurrentStock, lblCurrentStockValue,
                lblDescription, txtDescription, btnSave, btnCancel
            });

            ClientSize = new Size(450, 370);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Product";
            Load += AddEditProductForm_Load;
            ResumeLayout(false);
        }

        private void BuildField(Label label, string text, int left, int top)
        {
            label.Text = text;
            label.Left = left;
            label.Top = top;
            label.Width = 130;
        }

        private void BuildTextBox(TextBox textBox, int left, int top, int width)
        {
            textBox.Left = left;
            textBox.Top = top;
            textBox.Width = width;
        }
    }
}
