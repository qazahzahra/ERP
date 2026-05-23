using System.Data;
using System.Data.SqlClient;
using WholesaleRetailERP.Models;

namespace WholesaleRetailERP.DAL
{
    internal class CustomerDAL
    {
        public DataTable List()
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT c.CustomerID,
                         c.CustomerName,
                         c.Phone,
                         c.Email,
                         c.Address,
                         c.CreatedDate,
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
                  ORDER BY c.CustomerID DESC;", con);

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
                @"SELECT CustomerID, CustomerName
                  FROM Customers
                  ORDER BY CustomerName;", con);

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new LookupItem
                {
                    Id = Convert.ToInt32(reader["CustomerID"]),
                    Name = reader["CustomerName"].ToString() ?? string.Empty
                });
            }

            return items;
        }

        public Customer? GetById(int customerId)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT CustomerID, CustomerName, Phone, Email, Address, CreatedDate
                  FROM Customers
                  WHERE CustomerID=@CustomerID;", con);

            cmd.Parameters.AddWithValue("@CustomerID", customerId);
            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new Customer
            {
                CustomerID = Convert.ToInt32(reader["CustomerID"]),
                Name = reader["CustomerName"].ToString() ?? string.Empty,
                Phone = reader["Phone"]?.ToString() ?? string.Empty,
                Email = reader["Email"]?.ToString() ?? string.Empty,
                Address = reader["Address"]?.ToString() ?? string.Empty,
                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
            };
        }

        public void Insert(Customer customer)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Customers(CustomerName, Phone, Email, Address)
                  VALUES(@Name, @Phone, @Email, @Address);", con);

            FillParameters(cmd, customer);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(Customer customer)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"UPDATE Customers
                  SET CustomerName=@Name,
                      Phone=@Phone,
                      Email=@Email,
                      Address=@Address
                  WHERE CustomerID=@CustomerID;", con);

            cmd.Parameters.AddWithValue("@CustomerID", customer.CustomerID);
            FillParameters(cmd, customer);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int customerId)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"IF EXISTS(SELECT 1 FROM Sales WHERE CustomerID=@CustomerID)
                      THROW 50004, 'Customer already used in sales.', 1;
                  IF EXISTS(SELECT 1 FROM CustomerPayments WHERE CustomerID=@CustomerID)
                      THROW 50005, 'Customer already has payments.', 1;
                  DELETE FROM Customers WHERE CustomerID=@CustomerID;", con);

            cmd.Parameters.AddWithValue("@CustomerID", customerId);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        private static void FillParameters(SqlCommand cmd, Customer customer)
        {
            cmd.Parameters.AddWithValue("@Name", customer.Name);
            cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(customer.Phone) ? DBNull.Value : customer.Phone);
            cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(customer.Email) ? DBNull.Value : customer.Email);
            cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(customer.Address) ? DBNull.Value : customer.Address);
        }
    }
}
