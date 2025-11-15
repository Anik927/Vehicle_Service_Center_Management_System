using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Final_Project.Controller;

namespace Final_Project.Model
{
    internal class Mechanics
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void AddMechanic(Mechanic a)
        {
            try
            {
                User user = a;
                Users users = new Users();
                int UserID = users.AddUser(user);

                SqlCommand cmd = sda.GetQuery("INSERT INTO Mechanic VALUES(@UserID, @Rating, @Status, @FeePerJob);");

                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@Rating", a.Rating);
                cmd.Parameters.AddWithValue("@Status", a.Status);
                cmd.Parameters.AddWithValue("@FeePerJob", a.FeePerJob);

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

        public Mechanic GetMechanicByUserID(int userID)
        {
            SqlCommand cmd = sda.GetQuery(@"SELECT u.Type, u.Name, u.Gender, u.Password, 
                                           u.PasswordResetCode, u.DateOfBirth, 
                                           u.BloodGroup, u.Email, 
                                           m.MechanicID, m.Rating, m.Status, m.FeePerJob
                                           FROM [User] u
                                           INNER JOIN Mechanic m ON u.UserID = m.UserID
                                           WHERE u.UserID = @UserID");

            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Connection.Open();

            SqlDataReader reader = cmd.ExecuteReader();
            Mechanic mechanic = null;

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
                int mechanicID = reader.GetInt32(8);
                float rating = Convert.ToSingle(reader.GetValue(9));
                string status = reader.GetString(10);
                int feePerJob = reader.GetInt32(11);


                mechanic = new Mechanic(type, name, gender, password,
                        passwordResetCode, dob, bloodGroup, email, rating, status, feePerJob);
                mechanic.MechanicID = mechanicID;
                mechanic.UserID = userID;
            }

            reader.Close();
            cmd.Connection.Close();

            return mechanic;
        }

        public int GetUserIDByMechanicID(int mechanicID)
        {
            int userID = -1;
            SqlCommand cmd = sda.GetQuery(@"SELECT UserID FROM Mechanic
                                           WHERE MechanicID = @MechanicID");

            cmd.Parameters.AddWithValue("@MechanicID", mechanicID);
            cmd.Connection.Open();
            
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                userID = Convert.ToInt32(reader["UserID"]);
            }
            reader.Close();
            cmd.Connection.Close();           

            return userID;
        }

        public void UpdateMechanic(Mechanic mechanic)
        {
            try
            {
                SqlCommand cmdUser = sda.GetQuery(
                                    "UPDATE [User] SET " +
                                    "Name = @Name, Gender = @Gender, Password = @Password, " +
                                    "PasswordResetCode = @PasswordResetCode, DateOfBirth = @DateOfBirth, " +
                                    "BloodGroup = @BloodGroup, Email = @Email " +
                                    "WHERE UserID = @UserID");
                cmdUser.Parameters.AddWithValue("@Name", mechanic.Name);
                cmdUser.Parameters.AddWithValue("@Gender", mechanic.Gender);
                cmdUser.Parameters.AddWithValue("@Password", mechanic.Password);
                cmdUser.Parameters.AddWithValue("@PasswordResetCode", mechanic.PasswordResetCode);
                cmdUser.Parameters.AddWithValue("@DateOfBirth", mechanic.DateOfBirth);
                cmdUser.Parameters.AddWithValue("@BloodGroup", mechanic.BloodGroup);
                cmdUser.Parameters.AddWithValue("@Email", mechanic.Email);
                cmdUser.Parameters.AddWithValue("@UserID", mechanic.UserID);

                SqlCommand cmdAdmin = sda.GetQuery(
                    "UPDATE Mechanic SET Rating = @Rating, Status = @Status, FeePerJob = @FeePerJob WHERE UserID = @UserID");

                cmdAdmin.Parameters.AddWithValue("@Rating", mechanic.Rating);
                cmdAdmin.Parameters.AddWithValue("@Status", mechanic.Status);
                cmdAdmin.Parameters.AddWithValue("@FeePerJob", mechanic.FeePerJob);
                cmdAdmin.Parameters.AddWithValue("@UserID", mechanic.UserID);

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

        public int SearchMechanic(int userID)
        {
            try
            {
                SqlCommand cmd = sda.GetQuery("SELECT MechanicID FROM Mechanic WHERE UserID = @UserID");
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int MechanicID = Convert.ToInt32(reader["MechanicID"]);
                    cmd.Connection.Close();
                    return MechanicID;
                }
                else
                {
                    cmd.Connection.Close();
                    throw new Exception("Mechanic not found.");
                }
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

        public void RemoveMechanic(int userID)
        {
            
            try
            {
                SqlCommand cmd = sda.GetQuery("DELETE FROM Appointment WHERE MechanicID = @MechanicID;DELETE FROM Mechanic WHERE UserID = @UserID; DELETE FROM [User] WHERE UserID = @UserID;");
                cmd.Parameters.AddWithValue("@UserID", userID);

                MechanicController rr = new MechanicController();
                Mechanic mechanic = rr.GetMechanicByUserID(userID);
                cmd.Parameters.AddWithValue("@MechanicID", mechanic.MechanicID);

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

        public List<Mechanic> GetAllMechanic()
        {
            SqlCommand cmd = sda.GetQuery(
                "SELECT u.UserID, u.Type, u.Name, u.Gender, u.Password, u.PasswordResetCode, " +
                "u.DateOfBirth, u.BloodGroup, u.Email, m.MechanicID, m.Rating, m.Status, m.FeePerJob " +
                "FROM [User] u JOIN Mechanic m ON u.UserID = m.UserID");

            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Mechanic> mechanicList = new List<Mechanic>();

            using (reader)
            {
                while (reader.Read())
                {
                    Mechanic c = new Mechanic();

                    
                    c.UserID = reader.GetInt32(0);
                    c.Type = reader.GetString(1);
                    c.Name = reader.GetString(2);
                    c.Gender = reader.GetString(3);
                    c.Password = "**********";
                    c.PasswordResetCode = reader.GetString(5);
                    c.DateOfBirth = reader.GetDateTime(6);
                    c.BloodGroup = reader.GetString(7);
                    c.Email = reader.GetString(8);

                    
                    c.MechanicID = reader.GetInt32(9);
                    c.Rating = Convert.ToSingle(reader.GetValue(10));
                    c.Status = reader.GetString(11);
                    c.FeePerJob = reader.GetInt32(12);

                    mechanicList.Add(c);
                }

                reader.Close();
            }

            cmd.Connection.Close();

            return mechanicList;
        }

    }
}
