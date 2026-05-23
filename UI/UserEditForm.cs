using WholesaleRetailERP.Models;

namespace wholesaleERP.UI
{
    public class UserEditForm : Form
    {
        private readonly TextBox txtFullName = new TextBox();
        private readonly TextBox txtUsername = new TextBox();
        private readonly TextBox txtPassword = new TextBox();
        private readonly ComboBox cmbRole = new ComboBox();

        public User UserData { get; private set; } = new User();

        public UserEditForm()
        {
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "User";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(380, 250);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            AddField("Full Name", txtFullName, 20);
            AddField("Username", txtUsername, 70);
            AddField("Password", txtPassword, 120);

            Label lblRole = new Label
            {
                Text = "Role",
                Left = 20,
                Top = 170,
                Width = 100
            };

            cmbRole.Left = 130;
            cmbRole.Top = 167;
            cmbRole.Width = 220;
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(new[] { "Admin", "User" });

            Button btnSave = new Button
            {
                Text = "Save",
                Left = 180,
                Top = 205,
                Width = 80
            };
            btnSave.Click += btnSave_Click;

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Left = 270,
                Top = 205,
                Width = 80
            };
            btnCancel.Click += (s, e) => Close();

            Controls.Add(lblRole);
            Controls.Add(cmbRole);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
        }

        private void AddField(string labelText, TextBox textBox, int top)
        {
            Label label = new Label
            {
                Text = labelText,
                Left = 20,
                Top = top,
                Width = 100
            };

            textBox.Left = 130;
            textBox.Top = top - 3;
            textBox.Width = 220;

            Controls.Add(label);
            Controls.Add(textBox);
        }

        public void LoadUser(User user)
        {
            UserData = user;
            txtFullName.Text = user.FullName;
            txtUsername.Text = user.Username;
            txtPassword.Text = user.Password;
            cmbRole.SelectedItem = string.IsNullOrWhiteSpace(user.Role) ? "User" : user.Role;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            UserData.FullName = txtFullName.Text.Trim();
            UserData.Username = txtUsername.Text.Trim();
            UserData.Password = txtPassword.Text.Trim();
            UserData.Role = cmbRole.SelectedItem.ToString() ?? "User";

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
