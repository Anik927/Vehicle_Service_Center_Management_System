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
    internal partial class ReceptionistDashBoardForm : Form
    {
        Receptionist receptionist;
        public ReceptionistDashBoardForm(Receptionist receptionist)
        {
            InitializeComponent();
            this.receptionist = receptionist;
        }

        private void ReceptionistDashBoardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void ReceptionistDashBoardForm_Load(object sender, EventArgs e)
        {
            userIDLabel.Text += receptionist.UserID;
            receptionistIDLabel.Text += receptionist.ReceptionistID;
            nameLabel.Text += receptionist.Name;
            genderLabel.Text += receptionist.Gender;
            passwordLabel.Text += "***********";
            codeLabel.Text = "***********";
            emailLabel.Text += receptionist.Email;
            DOBlabel.Text += receptionist.DateOfBirth;
            bloodGroupLabel.Text += receptionist.BloodGroup;
            shiftTimeLabel.Text += receptionist.ShiftTime;
        }

        private void codeLabel_MouseEnter(object sender, EventArgs e)
        {
            codeLabel.Text = receptionist.PasswordResetCode;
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

        private void deleteOwnButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            DeleteAccountForm deleteAccountForm = new DeleteAccountForm(receptionist);
            deleteAccountForm.Show();
        }

        private void updateOwnInfoButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateReceptionistForm updateReceptionistForm = new UpdateReceptionistForm(receptionist);
            updateReceptionistForm.Show();
            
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

        private void cancelAppointmentButton_Click(object sender, EventArgs e)
        {
            
        }

        private void addRemoveButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ReceptionistAddRemovePowerForm receptionistAddRemovePowerForm = new ReceptionistAddRemovePowerForm(receptionist);
            receptionistAddRemovePowerForm.Show();
        }

        private void editInfoButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ReceptionistEditForm ss = new ReceptionistEditForm(receptionist);
            ss.Show();
        }

        private void bookAppointmentsButton_Click(object sender, EventArgs e)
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
                    BookServiceForm ee = new BookServiceForm(receptionist, Convert.ToInt32(userID.Trim()));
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

        private void rescheduleAppointmentsButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            CancelAppointmentsForm cancelAppointmentsForm = new CancelAppointmentsForm(receptionist);
            cancelAppointmentsForm.Show();
        }
    }
}
