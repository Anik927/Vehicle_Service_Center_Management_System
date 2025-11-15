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
    internal partial class RemoveUserForm : Form
    {
        Admin admin;
        string userType;
        int userID;
        List<User> users = new List<User>();
        public RemoveUserForm(Admin admin)
        {
            InitializeComponent();
            this.admin = admin;
        }

        private void RemoveUserForm_Load(object sender, EventArgs e)
        {
            UserController ss = new UserController();
            users = ss.GetAllUser();
            dataGridView1.DataSource = users;
            dataGridView1.Columns["Password"].Visible = false;
            dataGridView1.Columns["PasswordResetCode"].Visible = false;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchtext = textBox1.Text;

            var filterSet = users.Where(u => u.Name != null && u.Name.ToLower().Contains(searchtext)).ToList();

            dataGridView1.DataSource = filterSet;
            dataGridView1.Refresh();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminAddRemovePowerForm kk = new AdminAddRemovePowerForm(admin);
            kk.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(userType =="Admin")
            {
                AdminController ss = new AdminController();
                Admin removedAdmin= ss.GetAdminByUserID(userID);
                Console.WriteLine(admin.AdminType);
                if(admin.AdminType=="High")
                {
                    ss.RemoveAdmin(userID);
                    MessageBox.Show("Admin Removed Successfully");
                }

                else if (admin.AdminType == "Normal")
                {
                    if (removedAdmin.AdminType == "High")
                        MessageBox.Show("You don't have the authority, \nAs the admin you're trying to remove has a higher authority");
                    else
                    {
                        ss.RemoveAdmin(userID);
                        MessageBox.Show("Admin Removed Successfully");
                    }
                    }

                else if (admin.AdminType.Trim() == "Low")
                {
                    if (removedAdmin.AdminType == "Low")
                    {
                        ss.RemoveAdmin(userID);
                        MessageBox.Show("Admin Removed Successfully");
                    }

                    else
                    {
                        MessageBox.Show("You don't have the authority, \nAs the admin you're trying to remove has a higher authority");
                    }
                    }

            }

            else if(userType =="Customer")
            {
                CustomerController cc = new CustomerController();
                cc.RemoveCustomer(userID);
                MessageBox.Show("Customer Removed Successfully");
            }
            else if (userType =="Inventory Manager")
            {
                InventoryManagerController inventoryManagerController = new InventoryManagerController();
                inventoryManagerController.RemoveInventoryManager(userID);
                MessageBox.Show("Inventory Manager Removed Successfully");
            }
            else if (userType =="Receptionist")
            {
                ReceptionistController receptionistController = new ReceptionistController();
                receptionistController.RemoveReceptionist(userID);
                MessageBox.Show("Receptionist Removed Successfully");
            }
            else if (userType =="Mechanic")
            {
                MechanicController mechanicController = new MechanicController();
                mechanicController.RemoveMechanic(userID);
                MessageBox.Show("Mechanic Removed Successfully");
            }
            UserController kk = new UserController();
            dataGridView1.DataSource = kk.GetAllUser();
            dataGridView1.Refresh();


        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = dataGridView1.Rows[e.RowIndex];  
                userID = Convert.ToInt32(dvr.Cells[0].Value);
                userType = dvr.Cells[1].Value.ToString();

            }
        }
    }
}
