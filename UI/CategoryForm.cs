using WholesaleRetailERP.DAL;

namespace wholesaleERP.UI
{
    public partial class CategoryForm : Form
    {
        private readonly DataGridView dgvCategories = new DataGridView();

        public CategoryForm()
        {
            BuildSimpleUI();
        }

        private void BuildSimpleUI()
        {
            Text = "Categories";
            BackColor = Color.FromArgb(250, 250, 250);

            Panel header = new Panel
            {
                BackColor = Color.FromArgb(0, 120, 215),
                Dock = DockStyle.Top,
                Height = 55
            };

            header.Controls.Add(new Label
            {
                Text = "Categories",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Left = 15,
                Top = 12
            });

            dgvCategories.Dock = DockStyle.Fill;
            FormStyler.StyleGrid(dgvCategories);

            Panel bottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            Button btnAdd = CreateButton("Add", 15, Color.FromArgb(0, 150, 0), btnAdd_Click);
            Button btnEdit = CreateButton("Edit", 130, Color.FromArgb(0, 120, 215), btnEdit_Click);
            Button btnDelete = CreateButton("Delete", 245, Color.FromArgb(200, 50, 50), btnDelete_Click);
            Button btnRefresh = CreateButton("Refresh", 360, Color.FromArgb(90, 90, 90), (s, e) => LoadCategories());

            bottom.Controls.Add(btnAdd);
            bottom.Controls.Add(btnEdit);
            bottom.Controls.Add(btnDelete);
            bottom.Controls.Add(btnRefresh);

            Controls.Add(dgvCategories);
            Controls.Add(bottom);
            Controls.Add(header);
            Load += (s, e) => LoadCategories();
        }

        private Button CreateButton(string text, int left, Color color, EventHandler click)
        {
            Button button = new Button
            {
                Text = text,
                Left = left,
                Top = 18,
                Width = 100,
                Height = 34,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += click;
            return button;
        }

        private void LoadCategories()
        {
            try
            {
                FormStyler.BindGrid(dgvCategories, new CategoryDAL().List());
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }

        private int GetSelectedId()
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                return 0;
            }

            object? value = dgvCategories.SelectedRows[0].Cells["CategoryID"].Value;
            return value == null ? 0 : Convert.ToInt32(value);
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            ShowCategoryDialog(0);
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            int id = GetSelectedId();
            if (id <= 0)
            {
                MessageBox.Show("Please select a category.");
                return;
            }

            ShowCategoryDialog(id);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            int id = GetSelectedId();
            if (id <= 0)
            {
                MessageBox.Show("Please select a category.");
                return;
            }

            if (MessageBox.Show("Delete selected category?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                new CategoryDAL().Delete(id);
                LoadCategories();
            }
            catch (Exception ex)
            {
                FormStyler.ShowError(ex);
            }
        }

        private void ShowCategoryDialog(int categoryId)
        {
            CategoryDAL dal = new CategoryDAL();
            string existingName = categoryId > 0 ? dal.GetById(categoryId)?.CategoryName ?? string.Empty : string.Empty;

            using Form form = new Form
            {
                Text = categoryId > 0 ? "Edit Category" : "Add Category",
                ClientSize = new Size(360, 150),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            Label label = new Label { Text = "Category Name", Left = 20, Top = 20, Width = 120 };
            TextBox textBox = new TextBox { Left = 150, Top = 17, Width = 180, Text = existingName };
            Button btnSave = new Button { Text = "Save", Left = 170, Top = 70, Width = 75 };
            Button btnCancel = new Button { Text = "Cancel", Left = 255, Top = 70, Width = 75 };

            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    MessageBox.Show("Category name is required.");
                    return;
                }

                try
                {
                    if (categoryId > 0)
                    {
                        dal.Update(categoryId, textBox.Text.Trim());
                    }
                    else
                    {
                        dal.Insert(textBox.Text.Trim());
                    }

                    form.DialogResult = DialogResult.OK;
                    form.Close();
                    LoadCategories();
                }
                catch (Exception ex)
                {
                    FormStyler.ShowError(ex);
                }
            };

            btnCancel.Click += (s, e) => form.Close();

            form.Controls.Add(label);
            form.Controls.Add(textBox);
            form.Controls.Add(btnSave);
            form.Controls.Add(btnCancel);
            form.ShowDialog(this);
        }
    }
}
