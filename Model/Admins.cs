using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project.Model
{
    internal class Admins
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void AddAdmin(Admin a)
        {
            try
            {
                User user = a;
                Users users = new Users();
                int UserID = users.AddUser(user);

                SqlCommand cmd = sda.GetQuery("INSERT INTO [Admin] VALUES(@UserID, @Type, @CreatedDate);");

                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@Type", a.AdminType);
                cmd.Parameters.AddWithValue("@CreatedDate", a.CreatedDate);

                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
                cmd.Connection.Close();

            }

            catch (SqlException ex)
            {
                Console.WriteLine("Database error: " + ex.Message);                
                throw;
            }
            
            catch (Exception ex)
            {
                Console.WriteLine("General error: " + ex.Message);
                throw;
            }           
        }

        public void RemoveAdmin(int userID)
        {
            try
            {
                SqlCommand cmd = sda.GetQuery("DELETE FROM [Admin] WHERE UserID = @UserID; DELETE FROM [User] WHERE UserID = @UserID;");
                cmd.Parameters.AddWithValue("@UserID", userID);

                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
                cmd.Connection.Close();
            }

            catch (SqlException ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("General error: " + ex.Message);
                throw;
            }
        }

        public void UpdateAdmin(Admin admin)
        {
            try
            {
                SqlCommand cmdUser = sda.GetQuery(
                                    "UPDATE [User] SET " +
                                    "Name = @Name, Gender = @Gender, Password = @Password, " +
                                    "PasswordResetCode = @PasswordResetCode, DateOfBirth = @DateOfBirth, " +
                                    "BloodGroup = @BloodGroup, Email = @Email " +
                                    "WHERE UserID = @UserID");
                cmdUser.Parameters.AddWithValue("@Name", admin.Name);
                cmdUser.Parameters.AddWithValue("@Gender", admin.Gender);
                cmdUser.Parameters.AddWithValue("@Password", admin.Password);
                cmdUser.Parameters.AddWithValue("@PasswordResetCode", admin.PasswordResetCode);
                cmdUser.Parameters.AddWithValue("@DateOfBirth", admin.DateOfBirth);
                cmdUser.Parameters.AddWithValue("@BloodGroup", admin.BloodGroup);
                cmdUser.Parameters.AddWithValue("@Email", admin.Email);
                cmdUser.Parameters.AddWithValue("@UserID", admin.UserID);

                SqlCommand cmdAdmin = sda.GetQuery(
                    "UPDATE [Admin] SET [Type] = @AdminType WHERE UserID = @UserID");

                cmdAdmin.Parameters.AddWithValue("@AdminType", admin.AdminType);
                cmdAdmin.Parameters.AddWithValue("@UserID", admin.UserID);

                cmdUser.Connection.Open();
                cmdUser.ExecuteNonQuery();
                cmdUser.Connection.Close();

                cmdAdmin.Connection.Open();
                cmdAdmin.ExecuteNonQuery();
                cmdAdmin.Connection.Close();               

            }

            catch (SqlException ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("General error: " + ex.Message);
                throw;
            }
        }

        public List<Admin> GetAllAdmin()
        {
            SqlCommand cmd = sda.GetQuery(
                "SELECT u.UserID, u.Type, u.Name, u.Gender, u.Password, u.PasswordResetCode, " +
                "u.DateOfBirth, u.BloodGroup, u.Email, a.AdminID, a.Type, a.CreatedDate " +
                "FROM [User] u JOIN [Admin] a ON u.UserID = a.UserID");

            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Admin> adminList = new List<Admin>();

            using (reader)
            {
                while (reader.Read())
                {
                    Admin c = new Admin();

                    
                    c.UserID = reader.GetInt32(0);
                    c.Type = reader.GetString(1);
                    c.Name = reader.GetString(2);
                    c.Gender = reader.GetString(3);
                    c.Password = "**********";
                    c.PasswordResetCode = reader.GetString(5);
                    c.DateOfBirth = reader.GetDateTime(6);
                    c.BloodGroup = reader.GetString(7);
                    c.Email = reader.GetString(8);

                    
                    c.AdminID = reader.GetInt32(9);
                    c.AdminType = reader.GetString(10);
                    c.CreatedDate = reader.GetDateTime(11);

                    adminList.Add(c);
                }

                reader.Close();
            }

            cmd.Connection.Close();

            return adminList;
        }

        public Admin GetAdminByUserID(int userID)
        {
            SqlCommand cmd = sda.GetQuery(@"SELECT u.Type, u.Name, u.Gender, u.Password, 
                                           u.PasswordResetCode, u.DateOfBirth, 
                                           u.BloodGroup, u.Email, 
                                           c.type, c.CreatedDate, c.AdminID
                                           FROM [User] u
                                           INNER JOIN [Admin] c ON u.UserID = c.UserID
                                           WHERE u.UserID = @UserID");

            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Connection.Open();

            SqlDataReader reader = cmd.ExecuteReader();
            Admin admin = null;

            if (reader.Read())
            {
                string type = reader.GetString(0);
                string name = reader.GetString(1);
                string gender = reader.GetString(2);
                string password = reader.GetString(3);
                string passwordResetCode = reader.GetString(4);
                DateTime dob = reader.GetDateTime(5);
                string bloodGroup = reader.GetString(6);
                string email = reader.GetString(7);
                string adminType = reader.GetString(8);
                DateTime createdDate = reader.GetDateTime(9);
                int adminID = reader.GetInt32(10);


                admin = new Admin(type, name, gender, password,
                        passwordResetCode, dob, bloodGroup, email,adminType,createdDate);
                admin.AdminID = adminID;
                admin.UserID = userID;
            }

            reader.Close();
            cmd.Connection.Close();

            return admin;
        }

    }
}

