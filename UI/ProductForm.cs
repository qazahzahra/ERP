using WholesaleRetailERP.DAL;

namespace wholesaleERP.UI
{
    public partial class ProductForm : Form
    {
        public ProductForm()
        {
            InitializeComponent();
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            FormStyler.StyleGrid(dgvProducts);
            RefreshProductGrid();
        }

        private int GetSelectedProductId()
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                return 0;
            }

            object? value = dgvProducts.SelectedRows[0].Cells["ProductID"].Value;
            return value == null ? 0 : Convert.ToInt32(value);
        }

        private void RefreshProductGrid()
        {
            try
            {
                FormStyler.BindGrid(dgvProducts, new ProductDAL().List());
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using AddEditProductForm form = new AddEditProductForm();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshProductGrid();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int productId = GetSelectedProductId();
            if (productId <= 0)
            {
                MessageBox.Show("Please select a product to edit.");
                return;
            }

            using AddEditProductForm form = new AddEditProductForm
            {
                IsEditMode = true,
                ProductID = productId
            };

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshProductGrid();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int productId = GetSelectedProductId();
            if (productId <= 0)
            {
                MessageBox.Show("Please select a product to delete.");
                return;
            }

            if (MessageBox.Show("Delete selected product?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                new ProductDAL().Delete(productId);
                RefreshProductGrid();
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }
    }
}
