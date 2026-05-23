using System.Data;
using WholesaleRetailERP.Models;

namespace wholesaleERP.UI
{
    public abstract class PartyManagementFormBase : Form
    {
        protected readonly DataGridView dgvList = new DataGridView();
        private readonly Button btnAdd = new Button();
        private readonly Button btnEdit = new Button();
        private readonly Button btnDelete = new Button();
        private readonly Button btnRefresh = new Button();

        protected PartyManagementFormBase(string title)
        {
            Text = title;
            BuildUi(title);
        }

        protected abstract string IdColumnName { get; }
        protected abstract DataTable GetData();
        protected abstract bool ShowEntryDialog(int id);
        protected abstract void DeleteRecord(int id);

        private void BuildUi(string title)
        {
            BackColor = Color.FromArgb(250, 250, 250);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(0, 120, 215)
            };

            Label lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Left = 15,
                Top = 12,
                AutoSize = true
            };

            header.Controls.Add(lblTitle);

            dgvList.Dock = DockStyle.Fill;
            FormStyler.StyleGrid(dgvList);

            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            ConfigureButton(btnAdd, "Add", 15, btnAdd_Click);
            ConfigureButton(btnEdit, "Edit", 135, btnEdit_Click, Color.FromArgb(0, 120, 215));
            ConfigureButton(btnDelete, "Delete", 255, btnDelete_Click, Color.FromArgb(200, 50, 50));
            ConfigureButton(btnRefresh, "Refresh", 375, btnRefresh_Click, Color.FromArgb(90, 90, 90));

            footer.Controls.Add(btnAdd);
            footer.Controls.Add(btnEdit);
            footer.Controls.Add(btnDelete);
            footer.Controls.Add(btnRefresh);

            Controls.Add(dgvList);
            Controls.Add(footer);
            Controls.Add(header);
            Load += PartyManagementFormBase_Load;
        }

        private void ConfigureButton(Button button, string text, int left, EventHandler handler, Color? color = null)
        {
            button.Text = text;
            button.Left = left;
            button.Top = 18;
            button.Width = 105;
            button.Height = 34;
            button.BackColor = color ?? Color.FromArgb(0, 150, 0);
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Click += handler;
        }

        private void PartyManagementFormBase_Load(object? sender, EventArgs e)
        {
            RefreshGrid();
        }

        protected void RefreshGrid()
        {
            try
            {
                FormStyler.BindGrid(dgvList, GetData());
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }

        protected int GetSelectedId()
        {
            if (dgvList.SelectedRows.Count == 0)
            {
                return 0;
            }

            object? value = dgvList.SelectedRows[0].Cells[IdColumnName].Value;
            return value == null ? 0 : Convert.ToInt32(value);
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (ShowEntryDialog(0))
            {
                RefreshGrid();
            }
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            int id = GetSelectedId();
            if (id <= 0)
            {
                MessageBox.Show("Please select a record first.");
                return;
            }

            if (ShowEntryDialog(id))
            {
                RefreshGrid();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            int id = GetSelectedId();
            if (id <= 0)
            {
                MessageBox.Show("Please select a record first.");
                return;
            }

            if (MessageBox.Show("Delete selected record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DeleteRecord(id);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            RefreshGrid();
        }
    }
}
