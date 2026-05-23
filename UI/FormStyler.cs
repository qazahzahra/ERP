using System.Data;
using System.Windows.Forms;

namespace wholesaleERP.UI
{
    internal static class FormStyler
    {
        public static void StyleGrid(DataGridView grid)
        {
            grid.AutoGenerateColumns = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
        }

        public static void BindGrid(DataGridView grid, DataTable table)
        {
            grid.DataSource = null;
            grid.DataSource = table;
            if (grid.Columns.Count > 0)
            {
                grid.ClearSelection();
            }
        }

        public static void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static decimal ParseDecimal(string text)
        {
            decimal.TryParse(text, out decimal value);
            return value;
        }
    }
}
