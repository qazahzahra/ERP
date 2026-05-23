using System.Data;
using System.Data.SqlClient;
using WholesaleRetailERP.Models;

namespace WholesaleRetailERP.DAL
{
    internal class PaymentDAL
    {
        public DataTable ListCustomerPayments()
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT p.PaymentID,
                         c.CustomerName,
                         ISNULL(s.InvoiceNo, 'Ledger Payment') AS ReferenceNo,
                         p.PaymentDate,
                         p.Amount,
                         p.PaymentMethod,
                         p.Notes
                  FROM CustomerPayments p
                  INNER JOIN Customers c ON c.CustomerID = p.CustomerID
                  LEFT JOIN Sales s ON s.SaleID = p.SaleID
                  ORDER BY p.PaymentID DESC;", con);

            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public DataTable ListVendorPayments()
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT p.PaymentID,
                         v.VendorName,
                         ISNULL(pu.PurchaseInvoiceNo, 'Ledger Payment') AS ReferenceNo,
                         p.PaymentDate,
                         p.Amount,
                         p.PaymentMethod,
                         p.Notes
                  FROM VendorPayments p
                  INNER JOIN Vendors v ON v.VendorID = p.VendorID
                  LEFT JOIN Purchases pu ON pu.PurchaseID = p.PurchaseID
                  ORDER BY p.PaymentID DESC;", con);

            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public void AddCustomerPayment(Payment payment)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();
            using SqlTransaction tx = con.BeginTransaction();

            try
            {
                using SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO CustomerPayments(CustomerID, SaleID, PaymentDate, Amount, PaymentMethod, Notes)
                      VALUES(@CustomerID, @SaleID, @PaymentDate, @Amount, @PaymentMethod, @Notes);", con, tx);

                cmd.Parameters.AddWithValue("@CustomerID", payment.PartyID);
                cmd.Parameters.AddWithValue("@SaleID", payment.ReferenceID == 0 ? DBNull.Value : payment.ReferenceID);
                cmd.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate);
                cmd.Parameters.AddWithValue("@Amount", payment.Amount);
                cmd.Parameters.AddWithValue("@PaymentMethod", string.IsNullOrWhiteSpace(payment.PaymentMethod) ? DBNull.Value : payment.PaymentMethod);
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(payment.Notes) ? DBNull.Value : payment.Notes);
                cmd.ExecuteNonQuery();

                if (payment.ReferenceID > 0)
                {
                    SaleDAL.UpdateSalePaidAmount(con, tx, payment.ReferenceID, payment.Amount);
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void AddVendorPayment(Payment payment)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();
            using SqlTransaction tx = con.BeginTransaction();

            try
            {
                using SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO VendorPayments(VendorID, PurchaseID, PaymentDate, Amount, PaymentMethod, Notes)
                      VALUES(@VendorID, @PurchaseID, @PaymentDate, @Amount, @PaymentMethod, @Notes);", con, tx);

                cmd.Parameters.AddWithValue("@VendorID", payment.PartyID);
                cmd.Parameters.AddWithValue("@PurchaseID", payment.ReferenceID == 0 ? DBNull.Value : payment.ReferenceID);
                cmd.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate);
                cmd.Parameters.AddWithValue("@Amount", payment.Amount);
                cmd.Parameters.AddWithValue("@PaymentMethod", string.IsNullOrWhiteSpace(payment.PaymentMethod) ? DBNull.Value : payment.PaymentMethod);
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(payment.Notes) ? DBNull.Value : payment.Notes);
                cmd.ExecuteNonQuery();

                if (payment.ReferenceID > 0)
                {
                    PurchaseDAL.UpdatePurchasePaidAmount(con, tx, payment.ReferenceID, payment.Amount);
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void DeleteCustomerPayment(int paymentId)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();
            using SqlTransaction tx = con.BeginTransaction();

            try
            {
                int saleId = 0;
                decimal amount = 0;

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT ISNULL(SaleID, 0) AS SaleID, Amount
                      FROM CustomerPayments
                      WHERE PaymentID=@PaymentID;", con, tx))
                {
                    cmd.Parameters.AddWithValue("@PaymentID", paymentId);
                    using SqlDataReader reader = cmd.ExecuteReader();
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException("Payment not found.");
                    }

                    saleId = Convert.ToInt32(reader["SaleID"]);
                    amount = Convert.ToDecimal(reader["Amount"]);
                }

                if (saleId > 0)
                {
                    SaleDAL.UpdateSalePaidAmount(con, tx, saleId, -amount);
                }

                using SqlCommand deleteCmd = new SqlCommand(
                    @"DELETE FROM CustomerPayments WHERE PaymentID=@PaymentID;", con, tx);
                deleteCmd.Parameters.AddWithValue("@PaymentID", paymentId);
                deleteCmd.ExecuteNonQuery();

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void DeleteVendorPayment(int paymentId)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();
            using SqlTransaction tx = con.BeginTransaction();

            try
            {
                int purchaseId = 0;
                decimal amount = 0;

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT ISNULL(PurchaseID, 0) AS PurchaseID, Amount
                      FROM VendorPayments
                      WHERE PaymentID=@PaymentID;", con, tx))
                {
                    cmd.Parameters.AddWithValue("@PaymentID", paymentId);
                    using SqlDataReader reader = cmd.ExecuteReader();
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException("Payment not found.");
                    }

                    purchaseId = Convert.ToInt32(reader["PurchaseID"]);
                    amount = Convert.ToDecimal(reader["Amount"]);
                }

                if (purchaseId > 0)
                {
                    PurchaseDAL.UpdatePurchasePaidAmount(con, tx, purchaseId, -amount);
                }

                using SqlCommand deleteCmd = new SqlCommand(
                    @"DELETE FROM VendorPayments WHERE PaymentID=@PaymentID;", con, tx);
                deleteCmd.Parameters.AddWithValue("@PaymentID", paymentId);
                deleteCmd.ExecuteNonQuery();

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
