using System.Data;
using System.Data.SqlClient;

namespace WholesaleRetailERP.DAL
{
    internal class ReportDAL
    {
        public DataTable GetStockReport()
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT p.ProductID,
                         p.ProductName,
                         c.CategoryName,
                         p.Barcode,
                         p.StockQuantity,
                         p.Unit,
                         p.CreatedDate
                  FROM Products p
                  INNER JOIN Categories c ON c.CategoryID = p.CategoryID
                  ORDER BY p.ProductName;", con);

            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public DataTable GetSalesReport(DateTime fromDate, DateTime toDate)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT s.SaleID,
                         s.InvoiceNo,
                         c.CustomerName,
                         s.SaleDate,
                         s.SubTotal,
                         s.DiscountAmount,
                         s.GrandTotal,
                         s.PaidAmount,
                         s.RemainingAmount,
                         s.PaymentStatus
                  FROM Sales s
                  INNER JOIN Customers c ON c.CustomerID = s.CustomerID
                  WHERE CAST(s.SaleDate AS DATE) BETWEEN @FromDate AND @ToDate
                  ORDER BY s.SaleDate DESC;", con);

            cmd.Parameters.AddWithValue("@FromDate", fromDate.Date);
            cmd.Parameters.AddWithValue("@ToDate", toDate.Date);

            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public DataTable GetPurchaseReport(DateTime fromDate, DateTime toDate)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT p.PurchaseID,
                         p.PurchaseInvoiceNo,
                         v.VendorName,
                         p.PurchaseDate,
                         p.SubTotal,
                         p.DiscountAmount,
                         p.GrandTotal,
                         p.PaidAmount,
                         p.RemainingAmount,
                         p.PaymentStatus
                  FROM Purchases p
                  INNER JOIN Vendors v ON v.VendorID = p.VendorID
                  WHERE CAST(p.PurchaseDate AS DATE) BETWEEN @FromDate AND @ToDate
                  ORDER BY p.PurchaseDate DESC;", con);

            cmd.Parameters.AddWithValue("@FromDate", fromDate.Date);
            cmd.Parameters.AddWithValue("@ToDate", toDate.Date);

            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public DataTable GetCustomerLedgerReport()
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT c.CustomerID,
                         c.CustomerName,
                         c.Phone,
                         ISNULL(s.TotalSales, 0) AS TotalSales,
                         ISNULL(p.TotalPayments, 0) AS TotalPayments,
                         ISNULL(s.TotalSales, 0) - ISNULL(p.TotalPayments, 0) AS Balance
                  FROM Customers c
                  LEFT JOIN
                  (
                      SELECT CustomerID, SUM(GrandTotal) AS TotalSales
                      FROM Sales
                      GROUP BY CustomerID
                  ) s ON s.CustomerID = c.CustomerID
                  LEFT JOIN
                  (
                      SELECT CustomerID, SUM(Amount) AS TotalPayments
                      FROM CustomerPayments
                      GROUP BY CustomerID
                  ) p ON p.CustomerID = c.CustomerID
                  ORDER BY c.CustomerName;", con);

            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public DataTable GetVendorLedgerReport()
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT v.VendorID,
                         v.VendorName,
                         v.Phone,
                         ISNULL(pu.TotalPurchases, 0) AS TotalPurchases,
                         ISNULL(pa.TotalPayments, 0) AS TotalPayments,
                         ISNULL(pu.TotalPurchases, 0) - ISNULL(pa.TotalPayments, 0) AS Balance
                  FROM Vendors v
                  LEFT JOIN
                  (
                      SELECT VendorID, SUM(GrandTotal) AS TotalPurchases
                      FROM Purchases
                      GROUP BY VendorID
                  ) pu ON pu.VendorID = v.VendorID
                  LEFT JOIN
                  (
                      SELECT VendorID, SUM(Amount) AS TotalPayments
                      FROM VendorPayments
                      GROUP BY VendorID
                  ) pa ON pa.VendorID = v.VendorID
                  ORDER BY v.VendorName;", con);

            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }
}
