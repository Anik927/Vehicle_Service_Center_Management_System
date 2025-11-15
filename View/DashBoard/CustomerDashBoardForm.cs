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
using Final_Project.View.DashBoard;

namespace Final_Project.Model
{
    internal partial class CustomerDashBoardForm : Form
    {
        Customer customer;
        public CustomerDashBoardForm(Customer customer)
        {
            InitializeComponent();
            this.customer = customer;
        }

        private void CustomerDashBoardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void CustomerDashBoardForm_Load(object sender, EventArgs e)
        {
            userIDLabel.Text += customer.UserID;
            customerIDLabel.Text += customer.CustomerID;
            nameLabel.Text += customer.Name;
            genderLabel.Text += customer.Gender;
            passwordLabel.Text += "***********";
            codeLabel.Text = "***********";
            emailLabel.Text += customer.Email;
            DOBlabel.Text += customer.DateOfBirth;
            bloodGroupLabel.Text += customer.BloodGroup;
            phoneNumberLabel.Text += customer.PhoneNumber;
        }

        private void codeLabel_MouseEnter(object sender, EventArgs e)
        {
            codeLabel.Text = customer.PasswordResetCode;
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

        private void button4_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.Red;
            btn.ForeColor = Color.White;
        }

        private void button4_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.LightGray;
            btn.ForeColor = Color.Black;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            DeleteAccountForm deleteAccountForm = new DeleteAccountForm(customer);
            deleteAccountForm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateCustomerForm updateCustomerForm = new UpdateCustomerForm(customer);
            updateCustomerForm.Show();
        }

        private void bookServiceButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            BookServiceForm kk = new BookServiceForm(customer,0);
            kk.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            CancelAppointmentsForm ff = new CancelAppointmentsForm(customer);
            ff.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ServiceListForm ff = new ServiceListForm(customer);
            ff.Show();
        }
    }
}
