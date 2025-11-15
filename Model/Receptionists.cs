using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project.Model
{
    internal class Receptionists
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public Receptionist GetReceptionistByUserID(int userID)
        {
            SqlCommand cmd = sda.GetQuery(@"SELECT u.Type, u.Name, u.Gender, u.Password, 
                                           u.PasswordResetCode, u.DateOfBirth, 
                                           u.BloodGroup, u.Email, 
                                           c.ShiftTime, c.ReceptionistID
                                           FROM [User] u
                                           INNER JOIN Receptionist c ON u.UserID = c.UserID
                                           WHERE u.UserID = @UserID");

            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Connection.Open();

            SqlDataReader reader = cmd.ExecuteReader();
            Receptionist receptionist = null;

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
                string shiftTime = reader.GetString(8);
                int receptionistID = reader.GetInt32(9);


                receptionist = new Receptionist(type, name, gender, password,
                        passwordResetCode, dob, bloodGroup, email,shiftTime);
                receptionist.ReceptionistID = receptionistID;
                receptionist.UserID = userID;
            }

            reader.Close();
            cmd.Connection.Close();

            return receptionist;
        }

        public void AddReceptionist(Receptionist a)
        {
            try
            {
                User user = a;
                Users users = new Users();
                int UserID = users.AddUser(user);

                SqlCommand cmd = sda.GetQuery("INSERT INTO Receptionist VALUES(@UserID, @ShiftTime);");

                cmd.Parameters.AddWithValue("@UserID", UserID);
                cmd.Parameters.AddWithValue("@ShiftTime", a.ShiftTime);                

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

        public void RemoveReceptionist(int userID)
        {
            try
            {
                SqlCommand cmd = sda.GetQuery("DELETE FROM Receptionist WHERE UserID = @UserID; DELETE FROM [User] WHERE UserID = @UserID;");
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

        public List<Receptionist> GetAllReceptionist()
        {
            SqlCommand cmd = sda.GetQuery(
                "SELECT u.UserID, u.Type, u.Name, u.Gender, u.Password, u.PasswordResetCode, " +
                "u.DateOfBirth, u.BloodGroup, u.Email, r.ReceptionistID, r.ShiftTime " +
                "FROM [User] u JOIN Receptionist r ON u.UserID = r.UserID");

            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Receptionist> receptionistList = new List<Receptionist>();

            using (reader)
            {
                while (reader.Read())
                {
                    Receptionist c = new Receptionist();

                    
                    c.UserID = reader.GetInt32(0);
                    c.Type = reader.GetString(1);
                    c.Name = reader.GetString(2);
                    c.Gender = reader.GetString(3);
                    c.Password = "**********";
                    c.PasswordResetCode = reader.GetString(5);
                    c.DateOfBirth = reader.GetDateTime(6);
                    c.BloodGroup = reader.GetString(7);
                    c.Email = reader.GetString(8);

                    
                    c.ReceptionistID = reader.GetInt32(9);
                    c.ShiftTime = reader.GetString(10);

                    receptionistList.Add(c);
                }

                reader.Close();
            }

            cmd.Connection.Close();

            return receptionistList;
        }

        public void UpdateReceptionist(Receptionist receptionist)
        {
            try
            {
                SqlCommand cmdUser = sda.GetQuery(
                                    "UPDATE [User] SET " +
                                    "Name = @Name, Gender = @Gender, Password = @Password, " +
                                    "PasswordResetCode = @PasswordResetCode, DateOfBirth = @DateOfBirth, " +
                                    "BloodGroup = @BloodGroup, Email = @Email " +
                                    "WHERE UserID = @UserID");
                cmdUser.Parameters.AddWithValue("@Name", receptionist.Name);
                cmdUser.Parameters.AddWithValue("@Gender", receptionist.Gender);
                cmdUser.Parameters.AddWithValue("@Password", receptionist.Password);
                cmdUser.Parameters.AddWithValue("@PasswordResetCode", receptionist.PasswordResetCode);
                cmdUser.Parameters.AddWithValue("@DateOfBirth", receptionist.DateOfBirth);
                cmdUser.Parameters.AddWithValue("@BloodGroup", receptionist.BloodGroup);
                cmdUser.Parameters.AddWithValue("@Email", receptionist.Email);
                cmdUser.Parameters.AddWithValue("@UserID", receptionist.UserID);

                SqlCommand cmdReceptionist = sda.GetQuery(
                    "UPDATE Receptionist SET ShiftTime = @ShiftTime WHERE UserID = @UserID");

                cmdReceptionist.Parameters.AddWithValue("@ShiftTime", receptionist.ShiftTime);
                cmdReceptionist.Parameters.AddWithValue("@UserID", receptionist.UserID);

                cmdUser.Connection.Open();
                cmdUser.ExecuteNonQuery();
                cmdUser.Connection.Close();

                cmdReceptionist.Connection.Open();
                cmdReceptionist.ExecuteNonQuery();
                cmdReceptionist.Connection.Close();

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

    }
}
