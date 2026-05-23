using System.Data;
using System.Data.SqlClient;
using WholesaleRetailERP.Models;

namespace WholesaleRetailERP.DAL
{
    internal class SaleDAL
    {
        public DataTable List()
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
                  ORDER BY s.SaleID DESC;", con);

            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public string GenerateInvoiceNo()
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT ISNULL(MAX(SaleID), 0) + 1 FROM Sales;", con);

            con.Open();
            int nextId = Convert.ToInt32(cmd.ExecuteScalar());
            return $"SAL-{nextId:0000}";
        }

        public void Create(Sale sale)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();
            using SqlTransaction tx = con.BeginTransaction();

            try
            {
                foreach (SaleItem item in sale.Items)
                {
                    int availableStock = ProductDAL.GetStockQuantity(con, tx, item.ProductID);
                    if (availableStock < item.Quantity)
                    {
                        throw new InvalidOperationException($"Not enough stock for product ID {item.ProductID}.");
                    }
                }

                int saleId;
                using (SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Sales
                      (
                          InvoiceNo, CustomerID, SaleDate, SubTotal,
                          DiscountAmount, GrandTotal, PaidAmount, PaymentStatus, UserID, Notes
                      )
                      OUTPUT INSERTED.SaleID
                      VALUES
                      (
                          @InvoiceNo, @CustomerID, @SaleDate, @SubTotal,
                          @DiscountAmount, @GrandTotal, @PaidAmount, @PaymentStatus, @UserID, @Notes
                      );", con, tx))
                {
                    FillSaleParameters(cmd, sale);
                    saleId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                foreach (SaleItem item in sale.Items)
                {
                    using SqlCommand itemCmd = new SqlCommand(
                        @"INSERT INTO SaleItems(SaleID, ProductID, Quantity, UnitPrice, TotalPrice)
                          VALUES(@SaleID, @ProductID, @Quantity, @UnitPrice, @TotalPrice);", con, tx);

                    itemCmd.Parameters.AddWithValue("@SaleID", saleId);
                    itemCmd.Parameters.AddWithValue("@ProductID", item.ProductID);
                    itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                    itemCmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                    itemCmd.Parameters.AddWithValue("@TotalPrice", item.TotalPrice);
                    itemCmd.ExecuteNonQuery();

                    ProductDAL.UpdateStock(con, tx, item.ProductID, -item.Quantity);
                    ProductDAL.InsertStockMovement(con, tx, item.ProductID, "Sale", -item.Quantity, saleId, sale.InvoiceNo);
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void Delete(int saleId)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();
            using SqlTransaction tx = con.BeginTransaction();

            try
            {
                List<(int ProductID, int Quantity)> items = new List<(int ProductID, int Quantity)>();

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT ProductID, Quantity
                      FROM SaleItems
                      WHERE SaleID=@SaleID;", con, tx))
                {
                    cmd.Parameters.AddWithValue("@SaleID", saleId);
                    using SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        items.Add((Convert.ToInt32(reader["ProductID"]), Convert.ToInt32(reader["Quantity"])));
                    }
                }

                foreach (var item in items)
                {
                    ProductDAL.UpdateStock(con, tx, item.ProductID, item.Quantity);
                }

                using (SqlCommand cmd = new SqlCommand(
                    @"DELETE FROM CustomerPayments WHERE SaleID=@SaleID;
                      DELETE FROM StockMovements WHERE ReferenceID=@SaleID AND MovementType='Sale';
                      DELETE FROM SaleItems WHERE SaleID=@SaleID;
                      DELETE FROM Sales WHERE SaleID=@SaleID;", con, tx))
                {
                    cmd.Parameters.AddWithValue("@SaleID", saleId);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public List<LookupItem> GetOpenSaleLookupByCustomer(int customerId)
        {
            List<LookupItem> items = new List<LookupItem>();
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT SaleID, InvoiceNo
                  FROM Sales
                  WHERE CustomerID=@CustomerID AND RemainingAmount > 0
                  ORDER BY SaleDate DESC;", con);

            cmd.Parameters.AddWithValue("@CustomerID", customerId);
            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new LookupItem
                {
                    Id = Convert.ToInt32(reader["SaleID"]),
                    Name = reader["InvoiceNo"].ToString() ?? string.Empty
                });
            }

            return items;
        }

        internal static void UpdateSalePaidAmount(SqlConnection con, SqlTransaction tx, int saleId, decimal amountToAdd)
        {
            using SqlCommand cmd = new SqlCommand(
                @"UPDATE Sales
                  SET PaidAmount = PaidAmount + @Amount,
                      PaymentStatus =
                          CASE
                              WHEN GrandTotal - (PaidAmount + @Amount) <= 0 THEN 'Paid'
                              WHEN PaidAmount + @Amount > 0 THEN 'Partial'
                              ELSE 'Pending'
                          END
                  WHERE SaleID=@SaleID;", con, tx);

            cmd.Parameters.AddWithValue("@Amount", amountToAdd);
            cmd.Parameters.AddWithValue("@SaleID", saleId);
            cmd.ExecuteNonQuery();
        }

        private static void FillSaleParameters(SqlCommand cmd, Sale sale)
        {
            cmd.Parameters.AddWithValue("@InvoiceNo", sale.InvoiceNo);
            cmd.Parameters.AddWithValue("@CustomerID", sale.CustomerID);
            cmd.Parameters.AddWithValue("@SaleDate", sale.TransactionDate);
            cmd.Parameters.AddWithValue("@SubTotal", sale.SubTotal);
            cmd.Parameters.AddWithValue("@DiscountAmount", sale.DiscountAmount);
            cmd.Parameters.AddWithValue("@GrandTotal", sale.GrandTotal);
            cmd.Parameters.AddWithValue("@PaidAmount", sale.PaidAmount);
            cmd.Parameters.AddWithValue("@PaymentStatus", sale.PaymentStatus);
            cmd.Parameters.AddWithValue("@UserID", sale.UserID);
            cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(sale.Notes) ? DBNull.Value : sale.Notes);
        }
    }
}
