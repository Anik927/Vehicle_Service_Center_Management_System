using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project.Model
{
    internal class Inventory_Managers
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void AddInventory_Manager(Inventory_Manager a)
        {
            try
            {
                User user = a;
                Users users = new Users();
                int UserID = users.AddUser(user);

                SqlCommand cmd = sda.GetQuery("INSERT INTO InventoryManager VALUES(@UserID);");

                cmd.Parameters.AddWithValue("@UserID", UserID);  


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

        public void RemoveInventoryManager(int userID)
        {
            try
            {
                SqlCommand cmd = sda.GetQuery("DELETE FROM InventoryManager WHERE UserID = @UserID; DELETE FROM [User] WHERE UserID = @UserID;");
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

        public void UpdateInventoryManager(Inventory_Manager inventory_Manager)
        {
            try
            {
                SqlCommand cmdUser = sda.GetQuery(
                                    "UPDATE [User] SET " +
                                    "Name = @Name, Gender = @Gender, Password = @Password, " +
                                    "PasswordResetCode = @PasswordResetCode, DateOfBirth = @DateOfBirth, " +
                                    "BloodGroup = @BloodGroup, Email = @Email " +
                                    "WHERE UserID = @UserID");
                cmdUser.Parameters.AddWithValue("@Name", inventory_Manager.Name);
                cmdUser.Parameters.AddWithValue("@Gender", inventory_Manager.Gender);
                cmdUser.Parameters.AddWithValue("@Password", inventory_Manager.Password);
                cmdUser.Parameters.AddWithValue("@PasswordResetCode", inventory_Manager.PasswordResetCode);
                cmdUser.Parameters.AddWithValue("@DateOfBirth", inventory_Manager.DateOfBirth);
                cmdUser.Parameters.AddWithValue("@BloodGroup", inventory_Manager.BloodGroup);
                cmdUser.Parameters.AddWithValue("@Email", inventory_Manager.Email);
                cmdUser.Parameters.AddWithValue("@UserID", inventory_Manager.UserID);                               

                cmdUser.Connection.Open();
                cmdUser.ExecuteNonQuery();
                cmdUser.Connection.Close();

                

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

        public Inventory_Manager GetInventoryManagerByUserID(int userID)
        {
            SqlCommand cmd = sda.GetQuery(@"SELECT u.Type, u.Name, u.Gender, u.Password, 
                                           u.PasswordResetCode, u.DateOfBirth, 
                                           u.BloodGroup, u.Email, 
                                           c.InventoryManagerID, c.InventoryManagerID
                                           FROM [User] u
                                           INNER JOIN InventoryManager c ON u.UserID = c.UserID
                                           WHERE u.UserID = @UserID");

            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Connection.Open();

            SqlDataReader reader = cmd.ExecuteReader();
            Inventory_Manager inventory_Manager = null;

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
                int inventorymanagerID = reader.GetInt32(8);


                inventory_Manager = new Inventory_Manager(type, name, gender, password,
                        passwordResetCode, dob, bloodGroup, email);
                inventory_Manager.InventoryManagerID = inventorymanagerID;
                inventory_Manager.UserID = userID;
            }

            reader.Close();
            cmd.Connection.Close();

            return inventory_Manager;
        }

        public List<Inventory_Manager> GetAllInventory_Manager()
        {
            SqlCommand cmd = sda.GetQuery(
                "SELECT u.UserID, u.Type, u.Name, u.Gender, u.Password, u.PasswordResetCode, " +
                "u.DateOfBirth, u.BloodGroup, u.Email, m.InventoryManagerID " +
                "FROM [User] u JOIN InventoryManager m ON u.UserID = m.UserID");

            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Inventory_Manager> inventory_ManagerList = new List<Inventory_Manager>();

            using (reader)
            {
                while (reader.Read())
                {
                    Inventory_Manager c = new Inventory_Manager();


                    c.UserID = reader.GetInt32(0);
                    c.Type = reader.GetString(1);
                    c.Name = reader.GetString(2);
                    c.Gender = reader.GetString(3);
                    c.Password = "**********";
                    c.PasswordResetCode = reader.GetString(5);
                    c.DateOfBirth = reader.GetDateTime(6);
                    c.BloodGroup = reader.GetString(7);
                    c.Email = reader.GetString(8);


                    c.InventoryManagerID = reader.GetInt32(9);

                    inventory_ManagerList.Add(c);
                }

                reader.Close();
            }

            cmd.Connection.Close();

            return inventory_ManagerList;
        }


    }
}
