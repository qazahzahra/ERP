using System.Data;
using System.Data.SqlClient;
using WholesaleRetailERP.Models;

namespace WholesaleRetailERP.DAL
{
    internal class ProductDAL
    {
        public DataTable List()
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
                  ORDER BY p.ProductID DESC;", con);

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
                @"SELECT ProductID, ProductName
                  FROM Products
                  ORDER BY ProductName;", con);

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new LookupItem
                {
                    Id = Convert.ToInt32(reader["ProductID"]),
                    Name = reader["ProductName"].ToString() ?? string.Empty
                });
            }

            return items;
        }

        public Product? GetById(int productId)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT p.ProductID,
                         p.ProductName,
                         p.CategoryID,
                         c.CategoryName,
                         p.Barcode,
                         p.StockQuantity,
                         p.Unit,
                         p.ProductDescription,
                         p.CreatedDate
                  FROM Products p
                  INNER JOIN Categories c ON c.CategoryID = p.CategoryID
                  WHERE p.ProductID=@ProductID;", con);

            cmd.Parameters.AddWithValue("@ProductID", productId);
            con.Open();

            using SqlDataReader reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new Product
            {
                ProductID = Convert.ToInt32(reader["ProductID"]),
                ProductName = reader["ProductName"].ToString() ?? string.Empty,
                CategoryID = Convert.ToInt32(reader["CategoryID"]),
                CategoryName = reader["CategoryName"].ToString() ?? string.Empty,
                Barcode = reader["Barcode"]?.ToString() ?? string.Empty,
                StockQuantity = Convert.ToInt32(reader["StockQuantity"]),
                Unit = reader["Unit"]?.ToString() ?? "PCS",
                ProductDescription = reader["ProductDescription"]?.ToString() ?? string.Empty,
                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
            };
        }

        public int Insert(Product product)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Products
                  (
                      ProductName, CategoryID, Barcode, StockQuantity, Unit, ProductDescription
                  )
                  OUTPUT INSERTED.ProductID
                  VALUES
                  (
                      @ProductName, @CategoryID, @Barcode, 0, @Unit, @ProductDescription
                  );", con);

            FillProductParameters(cmd, product);
            con.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Update(Product product)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"UPDATE Products
                  SET ProductName=@ProductName,
                      CategoryID=@CategoryID,
                      Barcode=@Barcode,
                      Unit=@Unit,
                      ProductDescription=@ProductDescription
                  WHERE ProductID=@ProductID;", con);

            cmd.Parameters.AddWithValue("@ProductID", product.ProductID);
            FillProductParameters(cmd, product);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int productId)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"IF EXISTS(SELECT 1 FROM SaleItems WHERE ProductID=@ProductID)
                      THROW 50002, 'Product already used in sales.', 1;
                  IF EXISTS(SELECT 1 FROM PurchaseItems WHERE ProductID=@ProductID)
                      THROW 50003, 'Product already used in purchases.', 1;
                  DELETE FROM StockMovements WHERE ProductID=@ProductID;
                  DELETE FROM Products WHERE ProductID=@ProductID;", con);

            cmd.Parameters.AddWithValue("@ProductID", productId);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        internal static int GetStockQuantity(SqlConnection con, SqlTransaction tx, int productId)
        {
            using SqlCommand cmd = new SqlCommand(
                @"SELECT StockQuantity FROM Products WHERE ProductID=@ProductID;", con, tx);
            cmd.Parameters.AddWithValue("@ProductID", productId);
            object? value = cmd.ExecuteScalar();
            return value == null ? 0 : Convert.ToInt32(value);
        }

        internal static void UpdateStock(SqlConnection con, SqlTransaction tx, int productId, int quantityChange)
        {
            using SqlCommand cmd = new SqlCommand(
                @"UPDATE Products
                  SET StockQuantity = StockQuantity + @QuantityChange
                  WHERE ProductID=@ProductID;", con, tx);

            cmd.Parameters.AddWithValue("@QuantityChange", quantityChange);
            cmd.Parameters.AddWithValue("@ProductID", productId);
            cmd.ExecuteNonQuery();
        }

        internal static void InsertStockMovement(SqlConnection con, SqlTransaction tx, int productId, string movementType, int quantity, int? referenceId, string notes)
        {
            using SqlCommand cmd = new SqlCommand(
                @"INSERT INTO StockMovements(ProductID, MovementType, Quantity, ReferenceID, Notes)
                  VALUES(@ProductID, @MovementType, @Quantity, @ReferenceID, @Notes);", con, tx);

            cmd.Parameters.AddWithValue("@ProductID", productId);
            cmd.Parameters.AddWithValue("@MovementType", movementType);
            cmd.Parameters.AddWithValue("@Quantity", quantity);
            cmd.Parameters.AddWithValue("@ReferenceID", (object?)referenceId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Notes", notes);
            cmd.ExecuteNonQuery();
        }

        private static void FillProductParameters(SqlCommand cmd, Product product)
        {
            cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
            cmd.Parameters.AddWithValue("@CategoryID", product.CategoryID);
            cmd.Parameters.AddWithValue("@Barcode", string.IsNullOrWhiteSpace(product.Barcode) ? DBNull.Value : product.Barcode);
            cmd.Parameters.AddWithValue("@Unit", string.IsNullOrWhiteSpace(product.Unit) ? "PCS" : product.Unit);
            cmd.Parameters.AddWithValue("@ProductDescription", string.IsNullOrWhiteSpace(product.ProductDescription) ? DBNull.Value : product.ProductDescription);
        }
    }
}
