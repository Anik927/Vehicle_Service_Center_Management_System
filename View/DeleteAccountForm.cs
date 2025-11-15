using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Final_Project.Controller;
using Final_Project.Model;

namespace Final_Project.View
{
    public partial class DeleteAccountForm : Form
    {
        int a, b;
        dynamic userType;
        public DeleteAccountForm(dynamic userType)
        {
            InitializeComponent();
            this.userType = userType;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if(userType is Customer customer)
            {
                this.Hide();
                CustomerDashBoardForm cdf = new CustomerDashBoardForm(customer);
                cdf.Show();
            }
            else if (userType is Admin admin)
            {
                this.Hide();
                AdminDashBoardForm cdf = new AdminDashBoardForm(admin);
                cdf.Show();
            }

            else if (userType is Inventory_Manager inventory_Manager)
            {
                this.Hide();
                InventoryManagerDashBoardForm cdf = new InventoryManagerDashBoardForm(inventory_Manager);
                cdf.Show();
            }
            
            else if (userType is Receptionist receptionist)
            {
                this.Hide();
                ReceptionistDashBoardForm cdf = new ReceptionistDashBoardForm(receptionist);
                cdf.Show();
            }

            else if (userType is Mechanic mechanic)
            {
                this.Hide();
                MechanicDashBoardForm cdf = new MechanicDashBoardForm(mechanic);
                cdf.Show();
            }

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int userSum;
            if (int.TryParse(sumTextBox.Text, out userSum))
            {
                if ((a + b) == userSum)
                {
                    DialogResult result = MessageBox.Show
                    (
                        "Are you sure you want to delete this?",
                        "Confirmation",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (result == DialogResult.Yes)
                    {
                        MessageBox.Show("Item deleted!");
                        if (userType is Customer customer)
                        {
                            CustomerController customerController = new CustomerController();
                            customerController.RemoveCustomer(customer.UserID);
                        }

                        else if (userType is Admin admin)
                        {
                            AdminController adminController = new AdminController();
                            adminController.RemoveAdmin(admin.UserID);
                        }

                        else if (userType is Inventory_Manager inventory_Manager)
                        {
                            InventoryManagerController inventoryManagerController = new InventoryManagerController();
                            inventoryManagerController.RemoveInventoryManager(inventory_Manager.UserID);
                        }

                        else if (userType is Receptionist receptionist)
                        {
                            ReceptionistController receptionistController = new ReceptionistController();
                            receptionistController.RemoveReceptionist(receptionist.UserID);
                        }

                        else if (userType is Mechanic mechanic)
                        {
                            MechanicController mechanicController = new MechanicController();
                            mechanicController.RemoveMechanic(mechanic.UserID);
                        }

                        this.Hide();
                        LoginForm loginForm = new LoginForm();
                        loginForm.Show();
                    }
                    else
                    {
                        MessageBox.Show("Deletion cancelled.");
                        this.Hide();
                        if (userType is Customer customer)
                        {
                            CustomerDashBoardForm cdf = new CustomerDashBoardForm(customer);
                            cdf.Show();
                        }

                        else if (userType is Admin admin)
                        {
                            AdminDashBoardForm cdf = new AdminDashBoardForm(admin);
                            cdf.Show();
                        }

                        else if (userType is Inventory_Manager inventory_Manager)
                        {
                            InventoryManagerDashBoardForm cdf = new InventoryManagerDashBoardForm(inventory_Manager);
                            cdf.Show();
                        }

                    }
                }

                else
                    MessageBox.Show("Invalid CAPTCHA");
            }
            else
                MessageBox.Show("Invalid CAPTCHA");
        }

        private void DeleteAccountForm_Load(object sender, EventArgs e)
        {
            Random random = new Random();
            a = random.Next(1, 100); 
                b =random.Next(1, 100);
            label3.Text = a + "+" + b + " : ";
        }
    }
}
