using WholesaleRetailERP.DAL;
using WholesaleRetailERP.Models;

namespace wholesaleERP.UI
{
    public partial class AddEditProductForm : Form
    {
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool IsEditMode { get; set; }

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int ProductID { get; set; }

        public AddEditProductForm()
        {
            InitializeComponent();
        }

        private void AddEditProductForm_Load(object sender, EventArgs e)
        {
            LoadCategories();

            if (!IsEditMode || ProductID <= 0)
            {
                return;
            }

            Product? product = new ProductDAL().GetById(ProductID);
            if (product == null)
            {
                return;
            }

            txtName.Text = product.ProductName;
            cmbCategory.SelectedValue = product.CategoryID;
            txtBarcode.Text = product.Barcode;
            lblCurrentStockValue.Text = product.StockQuantity.ToString();
            txtUnit.Text = product.Unit;
            txtDescription.Text = product.ProductDescription;
        }

        private void LoadCategories()
        {
            CategoryDAL dal = new CategoryDAL();
            cmbCategory.DataSource = dal.GetLookupItems();
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Product name is required.");
                return;
            }

            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Please select a category.");
                return;
            }

            Product product = new Product
            {
                ProductID = ProductID,
                ProductName = txtName.Text.Trim(),
                CategoryID = Convert.ToInt32(cmbCategory.SelectedValue),
                Barcode = txtBarcode.Text.Trim(),
                Unit = string.IsNullOrWhiteSpace(txtUnit.Text) ? "PCS" : txtUnit.Text.Trim(),
                ProductDescription = txtDescription.Text.Trim()
            };

            try
            {
                ProductDAL dal = new ProductDAL();
                if (IsEditMode)
                {
                    dal.Update(product);
                }
                else
                {
                    dal.Insert(product);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
