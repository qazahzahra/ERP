using WholesaleRetailERP.DAL;
using WholesaleRetailERP.Models;

namespace wholesaleERP.UI
{
    public partial class UserAccountForm : Form
    {
        public UserAccountForm()
        {
            InitializeComponent();
            Load += UserAccountForm_Load;
        }

        private void UserAccountForm_Load(object? sender, EventArgs e)
        {
            FormStyler.StyleGrid(dgvUsers);
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            try
            {
                FormStyler.BindGrid(dgvUsers, new UserManagementDAL().List());
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }

        private int GetSelectedId()
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                return 0;
            }

            object? value = dgvUsers.SelectedRows[0].Cells["UserID"].Value;
            return value == null ? 0 : Convert.ToInt32(value);
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            ShowUserDialog(0);
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            int userId = GetSelectedId();
            if (userId <= 0)
            {
                MessageBox.Show("Please select a user.");
                return;
            }

            ShowUserDialog(userId);
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            int userId = GetSelectedId();
            if (userId <= 0)
            {
                MessageBox.Show("Please select a user.");
                return;
            }

            if (MessageBox.Show("Delete selected user?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                new UserManagementDAL().Delete(userId);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }

        private void ShowUserDialog(int userId)
        {
            UserManagementDAL dal = new UserManagementDAL();
            User user = userId > 0 ? dal.GetById(userId) ?? new User() : new User { Role = "User" };

            using UserEditForm form = new UserEditForm();
            form.LoadUser(user);

            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                if (userId > 0)
                {
                    User updated = form.UserData;
                    updated.UserID = userId;
                    dal.Update(updated);
                }
                else
                {
                    dal.Insert(form.UserData);
                }

                RefreshGrid();
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }
    }
}
