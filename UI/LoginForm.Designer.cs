namespace wholesaleERP.UI
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel leftPanel;
        private Panel rightPanel;
        private Label lblBrand;
        private Label lblTagline;
        private Label lblWelcome;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtusername;
        private TextBox txtpassword;
        private Button loginbutton;
        private Label lblHint;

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
            leftPanel = new Panel();
            rightPanel = new Panel();
            lblBrand = new Label();
            lblTagline = new Label();
            lblWelcome = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            txtusername = new TextBox();
            txtpassword = new TextBox();
            loginbutton = new Button();
            lblHint = new Label();
            leftPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            SuspendLayout();

            leftPanel.BackColor = Color.FromArgb(16, 61, 120);
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 430;

            lblBrand.Text = "Wholesale ERP";
            lblBrand.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Left = 40;
            lblBrand.Top = 110;
            lblBrand.AutoSize = true;

            lblTagline.Text = "Manage products, vendors, customers, purchases, sales and balances in one connected system.";
            lblTagline.Font = new Font("Segoe UI", 12F);
            lblTagline.ForeColor = Color.FromArgb(220, 232, 245);
            lblTagline.Left = 40;
            lblTagline.Top = 180;
            lblTagline.Width = 320;
            lblTagline.Height = 110;

            leftPanel.Controls.Add(lblBrand);
            leftPanel.Controls.Add(lblTagline);

            rightPanel.Dock = DockStyle.Fill;
            rightPanel.BackColor = Color.FromArgb(246, 248, 252);

            lblWelcome.Text = "Sign In";
            lblWelcome.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(34, 45, 62);
            lblWelcome.Left = 110;
            lblWelcome.Top = 110;
            lblWelcome.AutoSize = true;

            lblUsername.Text = "Username";
            lblUsername.Left = 115;
            lblUsername.Top = 205;
            lblUsername.Width = 100;
            lblUsername.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            txtusername.Left = 115;
            txtusername.Top = 235;
            txtusername.Width = 340;
            txtusername.Height = 34;
            txtusername.Font = new Font("Segoe UI", 11F);

            lblPassword.Text = "Password";
            lblPassword.Left = 115;
            lblPassword.Top = 290;
            lblPassword.Width = 100;
            lblPassword.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            txtpassword.Left = 115;
            txtpassword.Top = 320;
            txtpassword.Width = 340;
            txtpassword.Height = 34;
            txtpassword.Font = new Font("Segoe UI", 11F);
            txtpassword.UseSystemPasswordChar = true;

            loginbutton.Text = "Login";
            loginbutton.Left = 115;
            loginbutton.Top = 385;
            loginbutton.Width = 340;
            loginbutton.Height = 46;
            loginbutton.FlatStyle = FlatStyle.Flat;
            loginbutton.FlatAppearance.BorderSize = 0;
            loginbutton.BackColor = Color.FromArgb(16, 61, 120);
            loginbutton.ForeColor = Color.White;
            loginbutton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            loginbutton.Click += btnLogin_Click;

            lblHint.Text = "Default login: admin / 123";
            lblHint.Left = 115;
            lblHint.Top = 446;
            lblHint.Width = 220;
            lblHint.ForeColor = Color.FromArgb(102, 112, 133);

            rightPanel.Controls.Add(lblWelcome);
            rightPanel.Controls.Add(lblUsername);
            rightPanel.Controls.Add(txtusername);
            rightPanel.Controls.Add(lblPassword);
            rightPanel.Controls.Add(txtpassword);
            rightPanel.Controls.Add(loginbutton);
            rightPanel.Controls.Add(lblHint);

            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 620);
            Controls.Add(rightPanel);
            Controls.Add(leftPanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Wholesale ERP Login";
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            rightPanel.ResumeLayout(false);
            rightPanel.PerformLayout();
            ResumeLayout(false);
        }
    }
}
