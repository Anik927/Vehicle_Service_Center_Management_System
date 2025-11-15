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
using Final_Project.View.DashBoard;

namespace Final_Project.View
{
    internal partial class MechanicDashBoardForm : Form
    {
        Mechanic mechanic;
        public MechanicDashBoardForm(Mechanic mechanic)
        {
            InitializeComponent();
            this.mechanic = mechanic;
        }

        private void MechanicDashBoardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void MechanicDashBoardForm_Load(object sender, EventArgs e)
        {
            userIDLabel.Text += mechanic.UserID;
            mechanicIDLabel.Text += mechanic.MechanicID;
            nameLabel.Text += mechanic.Name;
            genderLabel.Text += mechanic.Gender;
            passwordLabel.Text += "***********";
            codeLabel.Text = "***********";
            emailLabel.Text += mechanic.Email;
            DOBlabel.Text += mechanic.DateOfBirth;
            bloodGroupLabel.Text += mechanic.BloodGroup;
            ratingLabel.Text += mechanic.Rating;
            statusLabel.Text += mechanic.Status;
            feePerJobLabel.Text += mechanic.FeePerJob;
        }

        private void codeLabel_MouseEnter(object sender, EventArgs e)
        {
            codeLabel.Text = mechanic.PasswordResetCode;            
        }

        private void codeLabel_MouseLeave(object sender, EventArgs e)
        {
            codeLabel.Text = "***********";
        }

        private void deleteOwnButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            DeleteAccountForm deleteAccountForm = new DeleteAccountForm(mechanic);
            deleteAccountForm.Show();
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

        private void updateOwnInfoButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateMechanicForm updateRF = new UpdateMechanicForm(mechanic);
            updateRF.Show();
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

        private void addRemoveButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            JobListForm ll = new JobListForm(mechanic);
            ll.Show();
        }

        private void rescheduleAppointmentsButton_Click(object sender, EventArgs e)
        {

        }

        private void cancelAppointmentButton_Click(object sender, EventArgs e)
        {

        }

        private void bookAppointmentsButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditInventoryItemsForm jj = new EditInventoryItemsForm(mechanic);
            jj.Show();
        }
    }
}
