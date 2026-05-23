using WholesaleRetailERP.DAL;
using WholesaleRetailERP.Models;

namespace wholesaleERP.UI
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            AcceptButton = loginbutton;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            try
            {
                User? user = new UserDAL().Login(username, password);
                if (user == null)
                {
                    MessageBox.Show("Invalid username or password.");
                    txtpassword.Clear();
                    txtusername.Focus();
                    return;
                }

                DashboardForm dashboard = new DashboardForm(user);
                dashboard.Owner = this;
                dashboard.FormClosed += (s, args) =>
                {
                    if (!IsDisposed)
                    {
                        Show();
                    }
                };
                Hide();
                dashboard.Show();
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }
    }
}
