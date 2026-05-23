using System.Data;
using System.Data.SqlClient;
using WholesaleRetailERP.Models;

namespace WholesaleRetailERP.DAL
{
    internal class CategoryDAL
    {
        public DataTable List()
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT c.CategoryID,
                         c.CategoryName,
                         COUNT(p.ProductID) AS ProductCount
                  FROM Categories c
                  LEFT JOIN Products p ON p.CategoryID = c.CategoryID
                  GROUP BY c.CategoryID, c.CategoryName
                  ORDER BY c.CategoryName;", con);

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
                @"SELECT CategoryID, CategoryName
                  FROM Categories
                  ORDER BY CategoryName;", con);

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new LookupItem
                {
                    Id = Convert.ToInt32(reader["CategoryID"]),
                    Name = reader["CategoryName"].ToString() ?? string.Empty
                });
            }

            return items;
        }

        public Category? GetById(int categoryId)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT CategoryID, CategoryName
                  FROM Categories
                  WHERE CategoryID=@CategoryID;", con);

            cmd.Parameters.AddWithValue("@CategoryID", categoryId);
            con.Open();

            using SqlDataReader reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new Category
            {
                CategoryID = Convert.ToInt32(reader["CategoryID"]),
                CategoryName = reader["CategoryName"].ToString() ?? string.Empty
            };
        }

        public void Insert(string categoryName)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Categories(CategoryName)
                  VALUES(@CategoryName);", con);

            cmd.Parameters.AddWithValue("@CategoryName", categoryName);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(int categoryId, string categoryName)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"UPDATE Categories
                  SET CategoryName=@CategoryName
                  WHERE CategoryID=@CategoryID;", con);

            cmd.Parameters.AddWithValue("@CategoryID", categoryId);
            cmd.Parameters.AddWithValue("@CategoryName", categoryName);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int categoryId)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"IF EXISTS(SELECT 1 FROM Products WHERE CategoryID=@CategoryID)
                      THROW 50001, 'Category is already used by products.', 1;
                  DELETE FROM Categories WHERE CategoryID=@CategoryID;", con);

            cmd.Parameters.AddWithValue("@CategoryID", categoryId);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
