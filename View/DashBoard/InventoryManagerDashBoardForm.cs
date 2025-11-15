using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Final_Project.View;

namespace Final_Project.Model
{
    internal partial class InventoryManagerDashBoardForm : Form
    {
        Inventory_Manager inventory_Manager;
        public InventoryManagerDashBoardForm(Inventory_Manager inventory_Manager)
        {
            InitializeComponent();
            this.inventory_Manager = inventory_Manager;

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

        private void InventoryManagerDashBoardForm_Load(object sender, EventArgs e)
        {
            userIDLabel.Text += inventory_Manager.UserID;
            customerIDLabel.Text += inventory_Manager.InventoryManagerID;
            nameLabel.Text += inventory_Manager.Name;
            genderLabel.Text += inventory_Manager.Gender;
            passwordLabel.Text += "***********";
            codeLabel.Text = "***********";
            emailLabel.Text += inventory_Manager.Email;
            DOBlabel.Text += inventory_Manager.DateOfBirth;
            bloodGroupLabel.Text += inventory_Manager.BloodGroup;
        }

        private void InventoryManagerDashBoardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void codeLabel_MouseEnter(object sender, EventArgs e)
        {
            codeLabel.Text = inventory_Manager.PasswordResetCode;
        }

        private void codeLabel_MouseLeave(object sender, EventArgs e)
        {
            codeLabel.Text = "***********";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            DeleteAccountForm daf = new DeleteAccountForm(inventory_Manager);
            daf.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateInventoryManagerFrom jj = new UpdateInventoryManagerFrom(inventory_Manager);
            jj.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            InventoryItemsViewForm daf = new InventoryItemsViewForm(inventory_Manager);
            daf.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditInventoryItemsForm ff = new EditInventoryItemsForm(inventory_Manager);
            ff.Show();
        }
    }
}
