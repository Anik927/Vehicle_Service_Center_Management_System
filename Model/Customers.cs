using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Final_Project.Controller;

namespace Final_Project.Model
{
    internal class Customers
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();
        int userID;
        string phoneNumber;

        public void AddCustomer(int userID, string phoneNumber)
        {
            try
            {
                this.userID = userID;
                this.phoneNumber = phoneNumber;

                SqlCommand cmd = sda.GetQuery("INSERT INTO Customer VALUES(@UserID, @PhoneNumber);");
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);              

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

        public void RemoveCustomer(int userID)
        {
            try
            {               
                SqlCommand cmd = sda.GetQuery("DELETE FROM Appointment WHERE CustomerID = @CustomerID; DELETE FROM Customer WHERE UserID = @UserID; DELETE FROM [User] WHERE UserID = @UserID;");
                cmd.Parameters.AddWithValue("@UserID", userID);
                CustomerController l = new CustomerController();
                Customer customer = l.GetCustomerByUserID(userID);
                cmd.Parameters.AddWithValue("@CustomerID", customer.CustomerID);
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

        public Customer GetCustomerByUserID(int userID)
        {
            SqlCommand cmd = sda.GetQuery(@"SELECT u.Type, u.Name, u.Gender, u.Password, 
                                           u.PasswordResetCode, u.DateOfBirth, 
                                           u.BloodGroup, u.Email, 
                                           c.PhoneNumber, c.CustomerID
                                           FROM [User] u
                                           INNER JOIN Customer c ON u.UserID = c.UserID
                                           WHERE u.UserID = @UserID");

            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Connection.Open();

            SqlDataReader reader = cmd.ExecuteReader();
            Customer customer = null;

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
                string phoneNumber = reader.GetString(8);
                int customerID = reader.GetInt32(9);
                

                customer = new Customer(type, name, gender, password, 
                        passwordResetCode, dob, bloodGroup, email, phoneNumber);
                customer.CustomerID = customerID;
                customer.UserID = userID;
            }

            reader.Close();
            cmd.Connection.Close();

            return customer;
        }

        public Customer GetCustomerByCustomerID(int customerID)
        {
            SqlCommand cmd = sda.GetQuery(@"SELECT u.Type, u.Name, u.Gender, u.Password, 
                                           u.PasswordResetCode, u.DateOfBirth, 
                                           u.BloodGroup, u.Email, 
                                           c.PhoneNumber, c.UserID
                                           FROM [User] u
                                           INNER JOIN Customer c ON u.UserID = c.UserID
                                           WHERE c.CustomerID = @CustomerID");

            cmd.Parameters.AddWithValue("@CustomerID", customerID);
            cmd.Connection.Open();

            SqlDataReader reader = cmd.ExecuteReader();
            Customer customer = null;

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
                string phoneNumber = reader.GetString(8);
                int userID = reader.GetInt32(9);                


                customer = new Customer(type, name, gender, password,
                        passwordResetCode, dob, bloodGroup, email, phoneNumber);
                customer.CustomerID = customerID;
                customer.UserID = userID;
            }

            reader.Close();
            cmd.Connection.Close();

            return customer;
        }

        public void UpdateCustomer(Customer customer)
        {
            try
            {
                SqlCommand cmdUser = sda.GetQuery(
                                    "UPDATE [User] SET " +
                                    "Name = @Name, Gender = @Gender, Password = @Password, " +
                                    "PasswordResetCode = @PasswordResetCode, DateOfBirth = @DateOfBirth, " +
                                    "BloodGroup = @BloodGroup, Email = @Email " +
                                    "WHERE UserID = @UserID");
                cmdUser.Parameters.AddWithValue("@Name", customer.Name);
                cmdUser.Parameters.AddWithValue("@Gender", customer.Gender);
                cmdUser.Parameters.AddWithValue("@Password", customer.Password);
                cmdUser.Parameters.AddWithValue("@PasswordResetCode", customer.PasswordResetCode);
                cmdUser.Parameters.AddWithValue("@DateOfBirth", customer.DateOfBirth);
                cmdUser.Parameters.AddWithValue("@BloodGroup", customer.BloodGroup);
                cmdUser.Parameters.AddWithValue("@Email", customer.Email);
                cmdUser.Parameters.AddWithValue("@UserID", customer.UserID);

                SqlCommand cmdCustomer = sda.GetQuery(
                    "UPDATE Customer SET PhoneNumber = @PhoneNumber WHERE UserID = @UserID");

                cmdCustomer.Parameters.AddWithValue("@PhoneNumber", customer.PhoneNumber);
                cmdCustomer.Parameters.AddWithValue("@UserID", customer.UserID);

                cmdUser.Connection.Open();
                cmdUser.ExecuteNonQuery();
                cmdUser.Connection.Close();

                cmdCustomer.Connection.Open();
                cmdCustomer.ExecuteNonQuery();
                cmdCustomer.Connection.Close();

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
        
        public int SearchCustomer(int userID)
        {
            try
            {
                SqlCommand cmd = sda.GetQuery("SELECT CustomerID FROM Customer WHERE UserID = @UserID");
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int customerID = Convert.ToInt32(reader["CustomerID"]);
                    cmd.Connection.Close(); 
                    return customerID;
                }
                else
                {
                    return 0;
                    //cmd.Connection.Close();
                    //throw new Exception("Customer not found.");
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

        public List<Customer> GetAllCustomer()
        {
            SqlCommand cmd = sda.GetQuery(
                "SELECT u.UserID, u.Type, u.Name, u.Gender, u.Password, u.PasswordResetCode, " +
                "u.DateOfBirth, u.BloodGroup, u.Email, c.CustomerID, c.PhoneNumber " +
                "FROM [User] u JOIN Customer c ON u.UserID = c.UserID");

            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Customer> customerList = new List<Customer>();

            using (reader)
            {
                while (reader.Read())
                {
                    Customer c = new Customer();

                    
                    c.UserID = reader.GetInt32(0);
                    c.Type = reader.GetString(1);
                    c.Name = reader.GetString(2);
                    c.Gender = reader.GetString(3);
                    c.Password = "**********";
                    c.PasswordResetCode = reader.GetString(5);
                    c.DateOfBirth = reader.GetDateTime(6);
                    c.BloodGroup = reader.GetString(7);
                    c.Email = reader.GetString(8);

                    
                    c.CustomerID = reader.GetInt32(9);
                    c.PhoneNumber = reader.GetString(10);

                    customerList.Add(c);
                }

                reader.Close();
            }

            cmd.Connection.Close();

            return customerList;
        }

    }
}
