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
using Final_Project.View.DashBoard;
using Microsoft.VisualBasic;

namespace Final_Project.View
{
    internal partial class AdminAddRemovePowerForm : Form
    {
        Admin admin;
        public AdminAddRemovePowerForm(Admin admin)
        {
            InitializeComponent();
            this.admin = admin;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminDashBoardForm adminDashBoardForm = new AdminDashBoardForm(admin);
            adminDashBoardForm.Show();
        }

        private void AdminAddRemovePowerForm_Load(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddCustomerForm addCustomerForm = new AddCustomerForm(admin);
            addCustomerForm.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Hide();
            RemoveCustomerForm removeCustomerForm = new RemoveCustomerForm(admin);
            removeCustomerForm.Show();
        }

        private void AdminAddRemovePowerForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            this.Hide();
            CancelAppointmentsForm cancel = new CancelAppointmentsForm(admin);
            cancel.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddMechanicForm ss = new AddMechanicForm(admin);
            ss.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            RemoveMechanicForm ff = new RemoveMechanicForm(admin);
            ff.Show();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddVehicle a = new AddVehicle(admin);
            a.Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            string userID = Interaction.InputBox("Enter UserID:", "UserID To Book Appointment", "");
            int test;

            if (!string.IsNullOrWhiteSpace(userID))
            {
                CustomerController cc = new CustomerController();
                test = cc.SearchCustomer(Convert.ToInt32(userID.Trim()));

                if (test != 0)
                {
                    this.Hide();
                    MessageBox.Show($"You'er Now Booking Appointment For {userID}");
                    BookServiceForm ee = new BookServiceForm(admin, Convert.ToInt32(userID.Trim()));
                    ee.Show();
                }

                else
                {
                    MessageBox.Show("Wrong Input \nUser Does't Exist");
                }
            }
            else
            {
                MessageBox.Show("No input provided.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddReceptionistForm jjj = new AddReceptionistForm(admin);
            jjj.Show();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            this.Hide();
            RemoveVehicleForm kk = new RemoveVehicleForm(admin);
            kk.Show();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditInventoryItemsForm ff = new EditInventoryItemsForm(admin);
            ff.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            RemoveUserForm ll = new RemoveUserForm(admin);
            ll.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddAdminForm jk = new AddAdminForm(admin);
            jk.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddInventoryManagerForm aw = new AddInventoryManagerForm(admin);
            aw.Show();
        }
    }
}
