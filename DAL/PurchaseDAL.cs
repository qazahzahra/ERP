using System.Data;
using System.Data.SqlClient;
using WholesaleRetailERP.Models;

namespace WholesaleRetailERP.DAL
{
    internal class PurchaseDAL
    {
        public DataTable List()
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
                  ORDER BY p.PurchaseID DESC;", con);

            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public string GenerateInvoiceNo()
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT ISNULL(MAX(PurchaseID), 0) + 1 FROM Purchases;", con);

            con.Open();
            int nextId = Convert.ToInt32(cmd.ExecuteScalar());
            return $"PUR-{nextId:0000}";
        }

        public void Create(Purchase purchase)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();
            using SqlTransaction tx = con.BeginTransaction();

            try
            {
                int purchaseId;
                using (SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Purchases
                      (
                          PurchaseInvoiceNo, VendorID, PurchaseDate, SubTotal,
                          DiscountAmount, GrandTotal, PaidAmount, PaymentStatus, UserID, Notes
                      )
                      OUTPUT INSERTED.PurchaseID
                      VALUES
                      (
                          @PurchaseInvoiceNo, @VendorID, @PurchaseDate, @SubTotal,
                          @DiscountAmount, @GrandTotal, @PaidAmount, @PaymentStatus, @UserID, @Notes
                      );", con, tx))
                {
                    FillPurchaseParameters(cmd, purchase);
                    purchaseId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                foreach (PurchaseItem item in purchase.Items)
                {
                    using SqlCommand itemCmd = new SqlCommand(
                        @"INSERT INTO PurchaseItems(PurchaseID, ProductID, Quantity, UnitCost, TotalCost)
                          VALUES(@PurchaseID, @ProductID, @Quantity, @UnitCost, @TotalCost);", con, tx);

                    itemCmd.Parameters.AddWithValue("@PurchaseID", purchaseId);
                    itemCmd.Parameters.AddWithValue("@ProductID", item.ProductID);
                    itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                    itemCmd.Parameters.AddWithValue("@UnitCost", item.UnitPrice);
                    itemCmd.Parameters.AddWithValue("@TotalCost", item.TotalPrice);
                    itemCmd.ExecuteNonQuery();

                    ProductDAL.UpdateStock(con, tx, item.ProductID, item.Quantity);
                    ProductDAL.InsertStockMovement(con, tx, item.ProductID, "Purchase", item.Quantity, purchaseId, purchase.PurchaseInvoiceNo);
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void Delete(int purchaseId)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();
            using SqlTransaction tx = con.BeginTransaction();

            try
            {
                List<(int ProductID, int Quantity)> items = new List<(int ProductID, int Quantity)>();

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT ProductID, Quantity
                      FROM PurchaseItems
                      WHERE PurchaseID=@PurchaseID;", con, tx))
                {
                    cmd.Parameters.AddWithValue("@PurchaseID", purchaseId);
                    using SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        items.Add((Convert.ToInt32(reader["ProductID"]), Convert.ToInt32(reader["Quantity"])));
                    }
                }

                foreach (var item in items)
                {
                    int currentStock = ProductDAL.GetStockQuantity(con, tx, item.ProductID);
                    if (currentStock < item.Quantity)
                    {
                        throw new InvalidOperationException("Purchase cannot be deleted because some purchased stock has already been sold.");
                    }
                }

                foreach (var item in items)
                {
                    ProductDAL.UpdateStock(con, tx, item.ProductID, -item.Quantity);
                }

                using (SqlCommand cmd = new SqlCommand(
                    @"DELETE FROM VendorPayments WHERE PurchaseID=@PurchaseID;
                      DELETE FROM StockMovements WHERE ReferenceID=@PurchaseID AND MovementType='Purchase';
                      DELETE FROM PurchaseItems WHERE PurchaseID=@PurchaseID;
                      DELETE FROM Purchases WHERE PurchaseID=@PurchaseID;", con, tx))
                {
                    cmd.Parameters.AddWithValue("@PurchaseID", purchaseId);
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

        public List<LookupItem> GetOpenPurchaseLookupByVendor(int vendorId)
        {
            List<LookupItem> items = new List<LookupItem>();
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT PurchaseID, PurchaseInvoiceNo
                  FROM Purchases
                  WHERE VendorID=@VendorID AND RemainingAmount > 0
                  ORDER BY PurchaseDate DESC;", con);

            cmd.Parameters.AddWithValue("@VendorID", vendorId);
            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new LookupItem
                {
                    Id = Convert.ToInt32(reader["PurchaseID"]),
                    Name = reader["PurchaseInvoiceNo"].ToString() ?? string.Empty
                });
            }

            return items;
        }

        internal static void UpdatePurchasePaidAmount(SqlConnection con, SqlTransaction tx, int purchaseId, decimal amountToAdd)
        {
            using SqlCommand cmd = new SqlCommand(
                @"UPDATE Purchases
                  SET PaidAmount = PaidAmount + @Amount,
                      PaymentStatus =
                          CASE
                              WHEN GrandTotal - (PaidAmount + @Amount) <= 0 THEN 'Paid'
                              WHEN PaidAmount + @Amount > 0 THEN 'Partial'
                              ELSE 'Pending'
                          END
                  WHERE PurchaseID=@PurchaseID;", con, tx);

            cmd.Parameters.AddWithValue("@Amount", amountToAdd);
            cmd.Parameters.AddWithValue("@PurchaseID", purchaseId);
            cmd.ExecuteNonQuery();
        }

        private static void FillPurchaseParameters(SqlCommand cmd, Purchase purchase)
        {
            cmd.Parameters.AddWithValue("@PurchaseInvoiceNo", purchase.PurchaseInvoiceNo);
            cmd.Parameters.AddWithValue("@VendorID", purchase.VendorID);
            cmd.Parameters.AddWithValue("@PurchaseDate", purchase.TransactionDate);
            cmd.Parameters.AddWithValue("@SubTotal", purchase.SubTotal);
            cmd.Parameters.AddWithValue("@DiscountAmount", purchase.DiscountAmount);
            cmd.Parameters.AddWithValue("@GrandTotal", purchase.GrandTotal);
            cmd.Parameters.AddWithValue("@PaidAmount", purchase.PaidAmount);
            cmd.Parameters.AddWithValue("@PaymentStatus", purchase.PaymentStatus);
            cmd.Parameters.AddWithValue("@UserID", purchase.UserID);
            cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(purchase.Notes) ? DBNull.Value : purchase.Notes);
        }
    }
}
