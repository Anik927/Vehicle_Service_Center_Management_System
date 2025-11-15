using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Final_Project.Controller;
using Final_Project.Model;

namespace Final_Project.View
{
    internal partial class UpdateCustomerForm : Form
    {
        Customer customer = new Customer();
        public UpdateCustomerForm(Customer customer)
        {
            InitializeComponent();
            this.customer = customer;
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.Lime;
            btn.ForeColor = Color.Black;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.LightGray;
            btn.ForeColor = Color.Black;
        }

        private void UpdateCustomerForm_Load(object sender, EventArgs e)
        {
            nameTextBox.Text = customer.Name;
            if(customer.Gender=="Male")
                maleradioButton.Checked = true;
            else if (customer.Gender == "Female")
                femaleRadioButton.Checked = true;
            else
                mentalButton.Checked = true;
                passwordTextBox.Text = "**********";
            passResetCodeTextBox.Text = customer.PasswordResetCode;
            emailTextBox.Text = customer.Email;                        
            phoneNumberTextBox.Text = customer.PhoneNumber;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            CustomerDashBoardForm cdbf = new CustomerDashBoardForm(customer);
            cdbf.Show();
        }

        private void confirmPasswordLabel_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string DOB = "";
            
            if(!string.IsNullOrWhiteSpace(nameTextBox.Text) && !string.IsNullOrWhiteSpace(passwordTextBox.Text) && !string.IsNullOrWhiteSpace(confirmPasswordTextBox.Text)
                && !string.IsNullOrWhiteSpace(passResetCodeTextBox.Text) && !string.IsNullOrWhiteSpace(emailTextBox.Text)
                && !string.IsNullOrWhiteSpace(phoneNumberTextBox.Text) && (maleradioButton.Checked || femaleRadioButton.Checked || mentalButton.Checked)
                && daysDropDownBox.SelectedIndex != -1 && monthDropDownBox.SelectedIndex != -1 && yearDropDownBox.SelectedIndex != -1
                && bloodGroupDropDownBox.SelectedIndex != -1)
            {
                
                
                    if (Regex.IsMatch(nameTextBox.Text, @"^[a-zA-Z\s]{2,50}$"))
                        customer.Name = nameTextBox.Text;
                    else
                        MessageBox.Show("Apni ki elon mask er pola\nName amon kn\nName can have only letters, spaces");
                    if (passwordTextBox.Text == confirmPasswordTextBox.Text)
                    {
                        if (Regex.IsMatch(passwordTextBox.Text, @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$"))
                            customer.Password = passwordTextBox.Text;
                        else
                            MessageBox.Show("Password must have at least one letter, one number, and 6+ characters.");
                    }
                    else
                        MessageBox.Show("Kire Bhai\nKana naki\nPassword Doesn't Match");
                
                

                    if (Regex.IsMatch(passResetCodeTextBox.Text, @"^\d{6}$"))
                    customer.PasswordResetCode = passResetCodeTextBox.Text;
                    else
                        MessageBox.Show("Password Reset Code Must Be 6 Digit");

                    if (Regex.IsMatch(phoneNumberTextBox.Text, @"^(01)[0-9]{9}$") || Regex.IsMatch(phoneNumberTextBox.Text, @"^\+8801[0-9]{9}$"))
                    customer.PhoneNumber = phoneNumberTextBox.Text;
                    else
                        MessageBox.Show("Wrong input for number\nFollow These Format\n01xxxxxxxxx\n+8801xxxxxxxx");

                    if (Regex.IsMatch(emailTextBox.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    customer.Email = emailTextBox.Text;
                    else
                        MessageBox.Show("Incorrect Email Info");

                    customer.BloodGroup = bloodGroupDropDownBox.SelectedItem.ToString();

                    if (maleradioButton.Checked)
                    customer.Gender = maleradioButton.Text;
                    else if (femaleRadioButton.Checked)
                    customer.Gender = femaleRadioButton.Text;
                    else
                    customer.Gender = mentalButton.Text;

                    string day = daysDropDownBox.SelectedItem.ToString();
                    string year = yearDropDownBox.SelectedItem.ToString();
                    int monthNum = monthDropDownBox.SelectedIndex + 1;
                    string month = monthNum < 10 ? "0" + monthNum : monthNum.ToString();

                    DOB = $"{day}-{month}-{year}";
                    DOB = DOB.Trim();
                    DateTime newDOB = DateTime.ParseExact(DOB, "dd-MM-yyyy",
                          System.Globalization.CultureInfo.InvariantCulture);
                customer.DateOfBirth = newDOB;
                CustomerController customerController = new CustomerController();
                customer.Password = BCrypt.Net.BCrypt.HashPassword(customer.Password);
                customerController.UpdateCustomer(customer);
                MessageBox.Show("Updated Succesefully");
                this.Hide();
                CustomerDashBoardForm gg = new CustomerDashBoardForm(customer);
                gg.Show();
            }
                else
                    MessageBox.Show("Kire bhai \nFill all Info");

            


        }
    }
}


