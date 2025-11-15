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
    public partial class AddMechanicForm : Form
    {
        dynamic userType;
        public AddMechanicForm(dynamic userType)
        {
            InitializeComponent();
            this.userType = userType;
        }

        private void createCustomerButton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.LimeGreen;
            btn.ForeColor = Color.White;
        }

        private void createCustomerButton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.LightGray;
            btn.ForeColor = Color.Black;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (userType is Admin admin)
            {
                this.Hide();
                AdminAddRemovePowerForm cdf = new AdminAddRemovePowerForm(admin);
                cdf.Show();
            }

            else if (userType is Receptionist receptionist)
            {
                this.Hide();
                ReceptionistAddRemovePowerForm cdf = new ReceptionistAddRemovePowerForm(receptionist);
                cdf.Show();
            }
        }

        private void createCustomerButton_Click(object sender, EventArgs e)
        {
            bool flag = true;
            string name = "", password = "", passwordResetCode = "", rating = "", feePerJob = "", gender = "", phoneNumber = "", email = "", status = "", DOB = "", bloodGroup = "";
            if (!string.IsNullOrWhiteSpace(nameTextBox.Text) && !string.IsNullOrWhiteSpace(feePerTextBox.Text) && !string.IsNullOrWhiteSpace(passwordtextBox.Text)
                && !string.IsNullOrWhiteSpace(confirmPasswordTextBox.Text) && !string.IsNullOrWhiteSpace(passwordResetCodeTextBox.Text)
                && !string.IsNullOrWhiteSpace(emailTextBox.Text)
                && !string.IsNullOrWhiteSpace(ratingTextBox.Text) && (maleradioButton.Checked || femaleRadioButton.Checked || mentalButton.Checked)
                && comboBox1.SelectedIndex != -1 && daysDropDownBox.SelectedIndex != -1 && monthDropDownBox.SelectedIndex != -1 && yearDropDownBox.SelectedIndex != -1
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

                if (Regex.IsMatch(ratingTextBox.Text, @"^([0-4](\.\d{1,2})?|5(\.0{1,2})?)$"))
                    rating = ratingTextBox.Text;
                else
                {
                    MessageBox.Show("Incorrect Rating Info");
                    flag = false;
                }

                if (Regex.IsMatch(feePerTextBox.Text, @"^(0|[1-9]\d*)(\.\d{1,2})?$"))
                    feePerJob = feePerTextBox.Text;
                else
                {
                    MessageBox.Show("Incorrect FeePerJob Info");
                    flag = false;
                }

                if (Regex.IsMatch(emailTextBox.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    email = emailTextBox.Text;
                else
                {
                    MessageBox.Show("Incorrect Email Info");
                    flag = false;
                }
                                

                bloodGroup = bloodGroupDropDownBox.SelectedItem.ToString();
                status = comboBox1.SelectedItem.ToString();

                if (maleradioButton.Checked)
                    gender = maleradioButton.Text;
                else if (femaleRadioButton.Checked)
                    gender = femaleRadioButton.Text;
                else
                    gender = mentalButton.Text;

                string day = daysDropDownBox.SelectedItem.ToString();
                string year = yearDropDownBox.SelectedItem.ToString();
                int monthNum = monthDropDownBox.SelectedIndex + 1;
                string month = monthNum < 10 ? "0" + monthNum : monthNum.ToString();

                DOB = $"{day}-{month}-{year}";
                DOB = DOB.Trim();

                if (flag)
                {

                    UserController userController = new UserController();
                    MechanicController mechanicController = new MechanicController();

                    DateTime newDOB = DateTime.ParseExact(DOB, "dd-MM-yyyy",
                                  System.Globalization.CultureInfo.InvariantCulture);
                    string HasedPass = BCrypt.Net.BCrypt.HashPassword(password);

                    Mechanic tempMechanic = new Mechanic("Mechanic", name, gender, HasedPass, passwordResetCode,
                        newDOB, bloodGroup, email, Convert.ToSingle(rating), status, (Convert.ToInt32(feePerJob)));

                    mechanicController.AddMechanic(tempMechanic);

                    MessageBox.Show("Mechanic Cretaed Succesfully");

                    if (userType is Admin admin)
                    {
                        this.Hide();
                        AdminAddRemovePowerForm cdf = new AdminAddRemovePowerForm(admin);
                        cdf.Show();
                    }

                    else if (userType is Receptionist receptionist)
                    {
                        this.Hide();
                        ReceptionistAddRemovePowerForm cdf = new ReceptionistAddRemovePowerForm(receptionist);
                        cdf.Show();
                    }
                }
                else
                    MessageBox.Show("nFill Info Carefully");

            }
            else
                MessageBox.Show("Kire bhai \nFill all Info");

        }

        private void AddMechanicForm_Load(object sender, EventArgs e)
        {

        }
    }
}
