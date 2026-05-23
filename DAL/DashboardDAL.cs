using System.Data.SqlClient;
using WholesaleRetailERP.Models;

namespace WholesaleRetailERP.DAL
{
    internal class DashboardDAL
    {
        public DashboardStats GetStats()
        {
            DashboardStats stats = new DashboardStats();

            using SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();

            stats.ProductCount = GetIntValue(con, "SELECT COUNT(*) FROM Products;");
            stats.CategoryCount = GetIntValue(con, "SELECT COUNT(*) FROM Categories;");
            stats.CustomerCount = GetIntValue(con, "SELECT COUNT(*) FROM Customers;");
            stats.VendorCount = GetIntValue(con, "SELECT COUNT(*) FROM Vendors;");
            stats.TotalSalesAmount = GetDecimalValue(con, "SELECT ISNULL(SUM(GrandTotal), 0) FROM Sales;");
            stats.TotalPurchaseAmount = GetDecimalValue(con, "SELECT ISNULL(SUM(GrandTotal), 0) FROM Purchases;");
            stats.CustomerReceivable = GetDecimalValue(con, "SELECT ISNULL(SUM(GrandTotal - PaidAmount), 0) FROM Sales;");
            stats.VendorPayable = GetDecimalValue(con, "SELECT ISNULL(SUM(GrandTotal - PaidAmount), 0) FROM Purchases;");
            stats.TotalStockUnits = GetIntValue(con, "SELECT ISNULL(SUM(StockQuantity), 0) FROM Products;");

            return stats;
        }

        private static int GetIntValue(SqlConnection con, string query)
        {
            using SqlCommand cmd = new SqlCommand(query, con);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static decimal GetDecimalValue(SqlConnection con, string query)
        {
            using SqlCommand cmd = new SqlCommand(query, con);
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }
    }
}
