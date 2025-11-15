using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Xml.Linq;
using System.Windows.Forms;

namespace Final_Project.Model
{
    internal class Users
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public int AddUser(User user)
        {
            try
            {
                SqlCommand cmd = sda.GetQuery("INSERT INTO [User] VALUES(@Type, @Name, @Gender, @Password, @DateOfBirth, @BloodGroup, @Email, @PasswordResetCode) " +
                                              "SELECT SCOPE_IDENTITY();");
                cmd.Parameters.AddWithValue("@Type", user.Type);
                cmd.Parameters.AddWithValue("@Name", user.Name);
                cmd.Parameters.AddWithValue("@Gender", user.Gender);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@PasswordResetCode", user.PasswordResetCode);
                cmd.Parameters.AddWithValue("@DateOfBirth", user.DateOfBirth);
                cmd.Parameters.AddWithValue("@BloodGroup", user.BloodGroup);
                cmd.Parameters.AddWithValue("@Email", user.Email);

                cmd.Connection.Open();
                int newUserID = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Connection.Close();
                MessageBox.Show($"Your UserID : {newUserID}");
                return newUserID;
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

        public User SearchUser(int id)
        {
            try
            {
                SqlCommand cmd = sda.GetQuery("SELECT UserID, Type, Name, Gender, Password, DateOfBirth, BloodGroup, " +
                    "                          Email, PasswordResetCode FROM [User] WHERE UserID = @UserID");              
                cmd.Parameters.AddWithValue("@UserID", id);
                cmd.Connection.Open();
                var reader = cmd.ExecuteReader();

                User user = null;

                if (reader.Read())
                {
                    user = new User
                    {
                        UserID = Convert.ToInt32(reader["UserID"]),
                        Type = reader["Type"].ToString(),
                        Name = reader["Name"].ToString(),
                        Gender = reader["Gender"].ToString(),
                        Password = reader["Password"].ToString(),
                        DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]),
                        BloodGroup = reader["BloodGroup"].ToString(),
                        Email = reader["Email"].ToString(),
                        PasswordResetCode = reader["PasswordResetCode"].ToString()
                    };
                }
                else
                {
                    return user; 
                }

                return user;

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

        public List<User> GetAllUser()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM [User]");

            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<User> userList = new List<User>();

            using (reader)
            {
                while (reader.Read())
                {
                    User c = new User();


                    c.UserID = reader.GetInt32(0);
                    c.Type = reader.GetString(1);
                    c.Name = reader.GetString(2);
                    c.Gender = reader.GetString(3);
                    c.Password = "**********";
                    c.PasswordResetCode = reader.GetString(8);
                    c.DateOfBirth = reader.GetDateTime(5);
                    c.BloodGroup = reader.GetString(6);
                    c.Email = reader.GetString(7);                    

                    userList.Add(c);
                }

                reader.Close();
            }

            cmd.Connection.Close();

            return userList;
        }

    }
}
