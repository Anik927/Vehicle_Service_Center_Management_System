using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Final_Project.Controller;
using Final_Project.Model;

namespace Final_Project.View
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void SignUpForm_Load(object sender, EventArgs e)
        {

        }

        private void nameLabel_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void SignUpForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm lf = new LoginForm();
            lf.ShowDialog();
        }

        private void signUpButton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.LimeGreen;
            btn.ForeColor = Color.White;
        }

        private void signUpButton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.LightGray;
            btn.ForeColor = Color.Black;
        }

        private void signUpButton_Click(object sender, EventArgs e)
        {
            bool flag = true;
            string name="", password="", passwordResetCode = "", carModel="", licensePlate="", gender = "", phoneNumber = "", email = "", vehicleID = "", DOB = "", bloodGroup = "";
            if (!string.IsNullOrWhiteSpace(nameTextBox.Text) && !string.IsNullOrWhiteSpace(carModelTextBox.Text) && !string.IsNullOrWhiteSpace(passwordtextBox.Text)
                && !string.IsNullOrWhiteSpace(confirmPasswordTextBox.Text) && !string.IsNullOrWhiteSpace(passwordResetCodeTextBox.Text)
                && !string.IsNullOrWhiteSpace(phoneNumberTextBox.Text) && !string.IsNullOrWhiteSpace(emailTextBox.Text)
                && !string.IsNullOrWhiteSpace(licensePlateTextBox.Text) && (maleradioButton.Checked || femaleRadioButton.Checked || mentalButton.Checked)
                && daysDropDownBox.SelectedIndex != -1 && monthDropDownBox.SelectedIndex != -1 && yearDropDownBox.SelectedIndex != -1
                && bloodGroupDropDownBox.SelectedIndex != -1)
            {

                if (Regex.IsMatch(nameTextBox.Text, @"^[a-zA-Z\s]{2,50}$"))
                    name = nameTextBox.Text;
                else
                {
                    MessageBox.Show("Apni ki elon mask er pola\nName amon kn\nName can have only letters, spaces");
                    flag = false;
                }
                if (passwordtextBox.Text == confirmPasswordTextBox.Text)
                {
                    if (Regex.IsMatch(passwordtextBox.Text, @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$"))
                        password = passwordtextBox.Text;
                    else
                    {
                        MessageBox.Show("Password must have at least one letter, one number, and 6+ characters.");
                        flag = false;
                    }
                }
                else
                {
                    MessageBox.Show("Kire Bhai\nKana naki\nPassword Doesn't Match");
                    flag = false;
                }

                if (Regex.IsMatch(passwordResetCodeTextBox.Text, @"^\d{6}$"))
                    passwordResetCode = passwordResetCodeTextBox.Text;
                else
                {
                    MessageBox.Show("Password Reset Code Must Be 6 Digit");
                    flag = false;
                }

                if (Regex.IsMatch(phoneNumberTextBox.Text, @"^(01)[0-9]{9}$") || Regex.IsMatch(phoneNumberTextBox.Text, @"^\+8801[0-9]{9}$"))
                    phoneNumber = phoneNumberTextBox.Text;
                else
                {
                    MessageBox.Show("Wrong input for number\nFollow These Format\n01xxxxxxxxx\n+8801xxxxxxxx");
                    flag = false;
                }

                if (Regex.IsMatch(emailTextBox.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    email = emailTextBox.Text;
                else
                {
                    MessageBox.Show("Incorrect Email Info");
                    flag = false;
                }

                if (Regex.IsMatch(carModelTextBox.Text, @"^[A-Za-z0-9\- ]{2,30}$"))
                    carModel = carModelTextBox.Text;

                else
                {
                    MessageBox.Show("Incorrect Car Model Info");
                    flag = false;
                }

                licensePlate = licensePlateTextBox.Text;
                
                bloodGroup = bloodGroupDropDownBox.SelectedItem.ToString();
                
                if(maleradioButton.Checked)
                    gender=maleradioButton.Text;
                else if(femaleRadioButton.Checked)
                    gender= femaleRadioButton.Text;
                else
                    gender=mentalButton.Text;
                
                if (flag)
                {
                    string day = daysDropDownBox.SelectedItem.ToString();
                    string year = yearDropDownBox.SelectedItem.ToString();
                    int monthNum = monthDropDownBox.SelectedIndex + 1;
                    string month = monthNum < 10 ? "0" + monthNum : monthNum.ToString();

                    DOB = $"{day}-{month}-{year}";
                    DOB = DOB.Trim();

                    UserController userController = new UserController();
                    CustomerController customerController = new CustomerController();
                    VehicleController vehicleController = new VehicleController();

                    DateTime newDOB = DateTime.ParseExact(DOB, "dd-MM-yyyy",
                                  System.Globalization.CultureInfo.InvariantCulture);
                    string HasedPass = BCrypt.Net.BCrypt.HashPassword(password);

                    User tempUser = new User("Customer", name, gender, HasedPass, passwordResetCode,
                        newDOB, bloodGroup, email);
                    int tempUserID = userController.AddUser(tempUser);
                    customerController.AddCustomer(tempUserID, phoneNumber);

                    int customerID = customerController.SearchCustomer(tempUserID);

                    Console.WriteLine(customerID);

                    Vehicle vehicle = new Vehicle(customerID, licensePlate, carModel);
                    vehicleController.AddVehicle(vehicle);
                    MessageBox.Show("Signed Up Succesfully");
                    this.Hide();
                    SignUpDoneForm form = new SignUpDoneForm(tempUserID);
                    form.Show();
                }


            }
            else
                MessageBox.Show("Kire bhai \nFill all Info");

            

        }
    }
}
