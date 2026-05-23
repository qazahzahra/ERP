using System.Data;
using System.Data.SqlClient;
using WholesaleRetailERP.Models;

namespace WholesaleRetailERP.DAL
{
    internal class VendorDAL
    {
        public DataTable List()
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT v.VendorID,
                         v.VendorName,
                         v.Phone,
                         v.Email,
                         v.Address,
                         v.CreatedDate,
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
                  ORDER BY v.VendorID DESC;", con);

            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public List<LookupItem> GetLookupItems()
        {
            List<LookupItem> items = new List<LookupItem>();
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT VendorID, VendorName
                  FROM Vendors
                  ORDER BY VendorName;", con);

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new LookupItem
                {
                    Id = Convert.ToInt32(reader["VendorID"]),
                    Name = reader["VendorName"].ToString() ?? string.Empty
                });
            }

            return items;
        }

        public Vendor? GetById(int vendorId)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT VendorID, VendorName, Phone, Email, Address, CreatedDate
                  FROM Vendors
                  WHERE VendorID=@VendorID;", con);

            cmd.Parameters.AddWithValue("@VendorID", vendorId);
            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new Vendor
            {
                VendorID = Convert.ToInt32(reader["VendorID"]),
                Name = reader["VendorName"].ToString() ?? string.Empty,
                Phone = reader["Phone"]?.ToString() ?? string.Empty,
                Email = reader["Email"]?.ToString() ?? string.Empty,
                Address = reader["Address"]?.ToString() ?? string.Empty,
                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
            };
        }

        public void Insert(Vendor vendor)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Vendors(VendorName, Phone, Email, Address)
                  VALUES(@Name, @Phone, @Email, @Address);", con);

            FillParameters(cmd, vendor);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(Vendor vendor)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"UPDATE Vendors
                  SET VendorName=@Name,
                      Phone=@Phone,
                      Email=@Email,
                      Address=@Address
                  WHERE VendorID=@VendorID;", con);

            cmd.Parameters.AddWithValue("@VendorID", vendor.VendorID);
            FillParameters(cmd, vendor);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int vendorId)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"IF EXISTS(SELECT 1 FROM Purchases WHERE VendorID=@VendorID)
                      THROW 50006, 'Vendor already used in purchases.', 1;
                  IF EXISTS(SELECT 1 FROM VendorPayments WHERE VendorID=@VendorID)
                      THROW 50007, 'Vendor already has payments.', 1;
                  DELETE FROM Vendors WHERE VendorID=@VendorID;", con);

            cmd.Parameters.AddWithValue("@VendorID", vendorId);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        private static void FillParameters(SqlCommand cmd, Vendor vendor)
        {
            cmd.Parameters.AddWithValue("@Name", vendor.Name);
            cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(vendor.Phone) ? DBNull.Value : vendor.Phone);
            cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(vendor.Email) ? DBNull.Value : vendor.Email);
            cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(vendor.Address) ? DBNull.Value : vendor.Address);
        }
    }
}
