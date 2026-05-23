using WholesaleRetailERP.DAL;
using WholesaleRetailERP.Models;

namespace wholesaleERP.UI
{
    public partial class PurchaseForm : Form
    {
        private readonly User currentUser;

        public PurchaseForm() : this(new User { UserID = 1, FullName = "Admin", Role = "Admin" })
        {
        }

        public PurchaseForm(User user)
        {
            currentUser = user;
            InitializeComponent();
            Load += PurchaseForm_Load;
        }

        private void PurchaseForm_Load(object? sender, EventArgs e)
        {
            FormStyler.StyleGrid(dgvPurchases);
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            try
            {
                FormStyler.BindGrid(dgvPurchases, new PurchaseDAL().List());
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }

        private int GetSelectedPurchaseId()
        {
            if (dgvPurchases.SelectedRows.Count == 0)
            {
                return 0;
            }

            object? value = dgvPurchases.SelectedRows[0].Cells["PurchaseID"].Value;
            return value == null ? 0 : Convert.ToInt32(value);
        }

        private void btnNewPurchase_Click(object sender, EventArgs e)
        {
            using PurchaseEntryForm form = new PurchaseEntryForm(currentUser);
            if (form.ShowDialog(this) == DialogResult.OK || form.IsSaved)
            {
                RefreshGrid();
            }
        }

        private void btnDeletePurchase_Click(object sender, EventArgs e)
        {
            int purchaseId = GetSelectedPurchaseId();
            if (purchaseId <= 0)
            {
                MessageBox.Show("Please select a purchase first.");
                return;
            }

            if (MessageBox.Show("Delete selected purchase? This will also remove linked vendor payments and reverse purchased stock.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                new PurchaseDAL().Delete(purchaseId);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }
    }
}
