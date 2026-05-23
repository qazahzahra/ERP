using WholesaleRetailERP.DAL;
using WholesaleRetailERP.Models;

namespace wholesaleERP.UI
{
    public partial class SaleForm : Form
    {
        private readonly User currentUser;

        public SaleForm() : this(new User { UserID = 1, FullName = "Admin", Role = "Admin" })
        {
        }

        public SaleForm(User user)
        {
            currentUser = user;
            InitializeComponent();
            Load += SaleForm_Load;
        }

        private void SaleForm_Load(object? sender, EventArgs e)
        {
            FormStyler.StyleGrid(dgvSales);
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            try
            {
                FormStyler.BindGrid(dgvSales, new SaleDAL().List());
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }

        private int GetSelectedSaleId()
        {
            if (dgvSales.SelectedRows.Count == 0)
            {
                return 0;
            }

            object? value = dgvSales.SelectedRows[0].Cells["SaleID"].Value;
            return value == null ? 0 : Convert.ToInt32(value);
        }

        private void btnNewSale_Click(object sender, EventArgs e)
        {
            using SaleEntryForm form = new SaleEntryForm(currentUser);
            if (form.ShowDialog(this) == DialogResult.OK || form.IsSaved)
            {
                RefreshGrid();
            }
        }

        private void btnDeleteSale_Click(object sender, EventArgs e)
        {
            int saleId = GetSelectedSaleId();
            if (saleId <= 0)
            {
                MessageBox.Show("Please select a sale first.");
                return;
            }

            if (MessageBox.Show("Delete selected sale? This will also remove linked customer payments and restore stock.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                new SaleDAL().Delete(saleId);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }
    }
}
