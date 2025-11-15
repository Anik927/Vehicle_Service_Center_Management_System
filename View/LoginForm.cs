using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using BCrypt.Net;
using Final_Project.Controller;
using Final_Project.Model;
using Final_Project.View;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic;
using Final_Project.View.DashBoard;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;


namespace Final_Project
{
    public partial class LoginForm : Form
    {
        int selectedCustomerID;
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            //CustomerController c = new CustomerController();
            //List<Customer> list = c.GetAllCustomer();

            //comboBox1.DataSource = list.Select(cc => new { Display = $"{cc.CustomerID} -> {cc.Name}", Value = cc.CustomerID }).ToList();
            //comboBox1.DisplayMember = "Display";
            //comboBox1.ValueMember = "Value";            
        }

        private void Loginbutton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.Lime;
            btn.ForeColor = Color.Black;
            //selectedCustomerID = (int)comboBox1.SelectedValue;
            //Console.WriteLine("a"+selectedCustomerID+"a");
            //Console.WriteLine((comboBox1.SelectedText));
            //Console.WriteLine((int)comboBox1.SelectedValue);
        }

        private void Loginbutton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.LightGray;
            btn.ForeColor = Color.Black;
        }

        private void SignUpButton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.Blue;
            btn.ForeColor = Color.White;
        }

        private void SignUpButton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.LightGray;
            btn.ForeColor = Color.Black;
        }

        private void ForgotPasswordbutton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.Red;
            btn.ForeColor = Color.White;
        }

        private void ForgotPasswordbutton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.LightGray;
            btn.ForeColor = Color.Black;
        }

        private void ContactUsButton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.Cyan;
            btn.ForeColor = Color.Black;
        }

        private void ContactUsButton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.LightGray;
            btn.ForeColor = Color.Black;
        }

        private void loginbutton_Click(object sender, EventArgs e)
        {
            string userId = userIDTextBox.Text;
            string password = passwordTextBox.Text;
            

            //Console.WriteLine(passsword);

            UserController userController = new UserController();
            
            if (!string.IsNullOrWhiteSpace(userId) && !string.IsNullOrWhiteSpace(password))
            {                
                if (Regex.IsMatch(userId, @"^\d+$"))
                {
                    int userIdInt = int.Parse(userId.Trim());
                    User user = userController.SearchUser(userIdInt);
                    if (user != null)
                    {
                        if (BCrypt.Net.BCrypt.Verify(password, user.Password))
                        {
                            this.Hide();
                            WelcomeForm wf = new WelcomeForm(user);
                            wf.Show();
                        }

                        else
                            MessageBox.Show("Wrong Password");

                    }

                    else
                        MessageBox.Show("User Not Found");
                }
                else
                    MessageBox.Show("UserID must contain digits only!");
            }
            else
                MessageBox.Show("Empty UserID or Password");
        }

        private void signUpButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            SignUpForm suf = new SignUpForm();
            suf.Show();
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void forgotPasswordbutton_Click(object sender, EventArgs e)
        {
            this.Hide();
            ForgetPasswordForm dd = new ForgetPasswordForm();
            dd.Show();
        }

        private void contactUsButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Call 017xxxxxxxx or Visit www.####.com");
        }

        private void vehicleBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void userIDTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
