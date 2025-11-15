using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Final_Project.Model;

namespace Final_Project.View
{
    public partial class WelcomeForm : Form
    {
        User user;
        Customer customer = new Customer();
        Admin admin = new Admin();
        Inventory_Manager inventory_Manager = new Inventory_Manager();
        Receptionist receptionist = new Receptionist();
        Mechanic mechanic = new Mechanic();

        SqlDbDataAccess sda = new SqlDbDataAccess();

        public WelcomeForm(User user)
        {
            this.user = user;
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            if(user.Type=="Customer")
            {
                customer.UserID = user.UserID;
                customer.Type = user.Type;
                customer.Name = user.Name;
                customer.Gender = user.Gender;
                customer.Password = user.Password;
                customer.PasswordResetCode = user.PasswordResetCode;
                customer.DateOfBirth = user.DateOfBirth;
                customer.BloodGroup = user.BloodGroup;
                customer.Email = user.Email;

                SqlCommand cmd = sda.GetQuery("SELECT CustomerID,PhoneNumber FROM Customer WHERE UserID = @UserID");
                cmd.Parameters.AddWithValue("@UserID", customer.UserID);
                cmd.Connection.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    customer.CustomerID = Convert.ToInt32(reader["CustomerID"]);
                    customer.PhoneNumber = reader["PhoneNumber"].ToString();
                }
                else
                {
                    Console.WriteLine("Customer not found!");
                }
                cmd.Connection.Close();     
                
                this.Hide();
                CustomerDashBoardForm cdbf = new CustomerDashBoardForm(customer);
                cdbf.Show();

            }

            else if (user.Type =="Admin")
            {
                admin.UserID = user.UserID;
                admin.Type = user.Type;
                admin.Name = user.Name;
                admin.Gender = user.Gender;
                admin.Password = user.Password;
                admin.PasswordResetCode = user.PasswordResetCode;
                admin.DateOfBirth = user.DateOfBirth;
                admin.BloodGroup = user.BloodGroup;
                admin.Email = user.Email;

                SqlCommand cmd = sda.GetQuery("SELECT AdminID,Type,CreatedDate FROM [Admin] WHERE UserID = @UserID");
                cmd.Parameters.AddWithValue("@UserID", admin.UserID);
                cmd.Connection.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    admin.AdminID = Convert.ToInt32(reader["AdminID"]);
                    admin.AdminType = reader["Type"].ToString();
                    admin.CreatedDate = Convert.ToDateTime(reader["CreatedDate"]);
                }
                else
                {
                    Console.WriteLine("Admin not found!");
                }
                cmd.Connection.Close();

                this.Hide();
                AdminDashBoardForm adbf = new AdminDashBoardForm(admin);
                adbf.Show();
            }

            else if (user.Type == "Inventory Manager")
            {
                inventory_Manager.UserID = user.UserID;
                inventory_Manager.Type = user.Type;
                inventory_Manager.Name = user.Name;
                inventory_Manager.Gender = user.Gender;
                inventory_Manager.Password = user.Password;
                inventory_Manager.PasswordResetCode = user.PasswordResetCode;
                inventory_Manager.DateOfBirth = user.DateOfBirth;
                inventory_Manager.BloodGroup = user.BloodGroup;
                inventory_Manager.Email = user.Email;

                SqlCommand cmd = sda.GetQuery("SELECT InventoryManagerID FROM InventoryManager WHERE UserID = @UserID");
                cmd.Parameters.AddWithValue("@UserID", inventory_Manager.UserID);
                cmd.Connection.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    inventory_Manager.InventoryManagerID = Convert.ToInt32(reader["InventoryManagerID"]);                    
                }
                else
                {
                    Console.WriteLine("Inventory Manager not found!");
                }



                cmd.Connection.Close();

                this.Hide();
                InventoryManagerDashBoardForm adbf = new InventoryManagerDashBoardForm(inventory_Manager);
                adbf.Show();
            }

            else if (user.Type == "Receptionist")
            {
                receptionist.UserID = user.UserID;
                receptionist.Type = user.Type;
                receptionist.Name = user.Name;
                receptionist.Gender = user.Gender;
                receptionist.Password = user.Password;
                receptionist.PasswordResetCode = user.PasswordResetCode;
                receptionist.DateOfBirth = user.DateOfBirth;
                receptionist.BloodGroup = user.BloodGroup;
                receptionist.Email = user.Email;

                SqlCommand cmd = sda.GetQuery("SELECT ReceptionistID,ShiftTime FROM Receptionist WHERE UserID = @UserID");
                cmd.Parameters.AddWithValue("@UserID", receptionist.UserID);
                cmd.Connection.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    receptionist.ReceptionistID = Convert.ToInt32(reader["ReceptionistID"]);
                    receptionist.ShiftTime = reader["ShiftTime"].ToString();
                }
                else
                {
                    Console.WriteLine("Receptionist not found!");
                }



                cmd.Connection.Close();

                this.Hide();
                ReceptionistDashBoardForm adbf = new ReceptionistDashBoardForm(receptionist);
                adbf.Show();
            }

            else if (user.Type == "Mechanic")
            {
                mechanic.UserID = user.UserID;
                mechanic.Type = user.Type;
                mechanic.Name = user.Name;
                mechanic.Gender = user.Gender;
                mechanic.Password = user.Password;
                mechanic.PasswordResetCode = user.PasswordResetCode;
                mechanic.DateOfBirth = user.DateOfBirth;
                mechanic.BloodGroup = user.BloodGroup;
                mechanic.Email = user.Email;

                SqlCommand cmd = sda.GetQuery("SELECT MechanicID,Rating,Status,FeePerJob FROM Mechanic WHERE UserID = @UserID");
                cmd.Parameters.AddWithValue("@UserID", mechanic.UserID);
                cmd.Connection.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    mechanic.MechanicID = Convert.ToInt32(reader["MechanicID"]);
                    mechanic.Rating = Convert.ToSingle(reader["Rating"]);
                    mechanic.Status = reader["Status"].ToString();
                    mechanic.FeePerJob = Convert.ToInt32(reader["FeePerJob"]);
                }
                else
                {
                    Console.WriteLine("Mechanic not found!");
                }



                cmd.Connection.Close();

                this.Hide();
                MechanicDashBoardForm adbf = new MechanicDashBoardForm(mechanic);
                adbf.Show();
            }

        }

        private void WelcomeForm_Load(object sender, EventArgs e)
        {
            nameLabel.Text += user.Name;
            userTypeLabel.Text += user.Type;
        }

        private void WelcomeForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void nextButton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.Lime;
            btn.ForeColor = Color.Black;
        }

        private void nextButton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.LightGray;
            btn.ForeColor = Color.Black;
        }
    }
}
