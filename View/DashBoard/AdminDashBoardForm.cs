using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Final_Project.Model;

namespace Final_Project.View
{
    internal partial class AdminDashBoardForm : Form
    {
        Admin admin;
        public AdminDashBoardForm(Admin admin)
        {
            InitializeComponent();
            this.admin = admin;
        }

        private void AdminDashBoardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void AdminDashBoardForm_Load(object sender, EventArgs e)
        {
            userIDLabel.Text += admin.UserID;
            adminIDLabel.Text += admin.AdminID;
            adminTypeLabel.Text += admin.AdminType;
            nameLabel.Text += admin.Name;
            genderLabel.Text += admin.Gender;
            passwordLabel.Text += "***********";
            codeLabel.Text = "***********";
            emailLabel.Text += admin.Email;
            DOBlabel.Text += admin.DateOfBirth;
            bloodGroupLabel.Text += admin.BloodGroup;
            createdDateLabel.Text += admin.CreatedDate;
        }
       

        private void codeLabel_MouseEnter(object sender, EventArgs e)
        {
            codeLabel.Text = admin.PasswordResetCode;
        }

        private void codeLabel_MouseLeave(object sender, EventArgs e)
        {
            codeLabel.Text = "***********";
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

        private void logoutButton_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void logoutButton_MouseLeave(object sender, EventArgs e)
        {

        }

        private void deleteOwnButton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.Red;
            btn.ForeColor = Color.White;
        }

        private void deleteOwnButton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.LightGray;
            btn.ForeColor = Color.Black;
        }

        private void deleteOwnButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            DeleteAccountForm deleteAccountForm = new DeleteAccountForm(admin);
            deleteAccountForm.Show();
        }

        private void updateOwnInfoButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateAdminForm updateAdminForm = new UpdateAdminForm(admin);
            updateAdminForm.Show();
        }

        private void addRemoveButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminAddRemovePowerForm adminAddRemovePowerForm = new AdminAddRemovePowerForm(admin);
            adminAddRemovePowerForm.Show();
        }

        private void editInfoButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminEditPowerForm ss = new AdminEditPowerForm(admin);
            ss.Show();
        }
    }
}
