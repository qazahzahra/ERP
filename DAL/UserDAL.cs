using System.Data.SqlClient;
using WholesaleRetailERP.Models;

namespace WholesaleRetailERP.DAL
{
    internal class UserDAL
    {
        public User? Login(string username, string password)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT UserID, FullName, Username, Password, Role
                  FROM Users
                  WHERE Username=@Username AND Password=@Password;", con);

            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Password", password);

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new User
            {
                UserID = Convert.ToInt32(reader["UserID"]),
                FullName = reader["FullName"].ToString() ?? string.Empty,
                Username = reader["Username"].ToString() ?? string.Empty,
                Password = reader["Password"].ToString() ?? string.Empty,
                Role = reader["Role"].ToString() ?? string.Empty
            };
        }
    }
}
