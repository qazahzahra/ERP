using System.Data;
using System.Data.SqlClient;
using WholesaleRetailERP.Models;

namespace WholesaleRetailERP.DAL
{
    internal class UserManagementDAL
    {
        public DataTable List()
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT UserID, FullName, Username, Role
                  FROM Users
                  ORDER BY UserID DESC;", con);

            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public User? GetById(int userId)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"SELECT UserID, FullName, Username, Password, Role
                  FROM Users
                  WHERE UserID=@UserID;", con);

            cmd.Parameters.AddWithValue("@UserID", userId);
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

        public void Insert(User user)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Users(FullName, Username, Password, Role)
                  VALUES(@FullName, @Username, @Password, @Role);", con);

            FillUserParameters(cmd, user);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(User user)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"UPDATE Users
                  SET FullName=@FullName,
                      Username=@Username,
                      Password=@Password,
                      Role=@Role
                  WHERE UserID=@UserID;", con);

            cmd.Parameters.AddWithValue("@UserID", user.UserID);
            FillUserParameters(cmd, user);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int userId)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            using SqlCommand cmd = new SqlCommand(
                @"DELETE FROM Users WHERE UserID=@UserID;", con);

            cmd.Parameters.AddWithValue("@UserID", userId);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        private static void FillUserParameters(SqlCommand cmd, User user)
        {
            cmd.Parameters.AddWithValue("@FullName", user.FullName);
            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@Role", user.Role);
        }
    }
}
