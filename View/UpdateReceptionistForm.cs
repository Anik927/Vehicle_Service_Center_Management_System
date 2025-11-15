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
    internal partial class UpdateReceptionistForm : Form
    {
        Receptionist receptionist = new Receptionist();
        public UpdateReceptionistForm(Receptionist receptionist)
        {
            InitializeComponent();
            this.receptionist = receptionist;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ReceptionistDashBoardForm cdbf = new ReceptionistDashBoardForm(receptionist);
            cdbf.Show();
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

        private void UpdateReceptionistForm_Load(object sender, EventArgs e)
        {
            nameTextBox.Text = receptionist.Name;
            if (receptionist.Gender == "Male")
                maleradioButton.Checked = true;
            else if (receptionist.Gender == "Female")
                femaleRadioButton.Checked = true;
            else
                mentalButton.Checked = true;            
            passResetCodeTextBox.Text = receptionist.PasswordResetCode;
            emailTextBox.Text = receptionist.Email;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string DOB = "";

            if (!string.IsNullOrWhiteSpace(nameTextBox.Text) && !string.IsNullOrWhiteSpace(passwordTextBox.Text) && !string.IsNullOrWhiteSpace(confirmPasswordTextBox.Text)
                && !string.IsNullOrWhiteSpace(passResetCodeTextBox.Text) && !string.IsNullOrWhiteSpace(emailTextBox.Text)
                && comboBox1.SelectedIndex != -1 && (maleradioButton.Checked || femaleRadioButton.Checked || mentalButton.Checked)
                && daysDropDownBox.SelectedIndex != -1 && monthDropDownBox.SelectedIndex != -1 && yearDropDownBox.SelectedIndex != -1
                && bloodGroupDropDownBox.SelectedIndex != -1)
            {

                bool flag = true;
                if (Regex.IsMatch(nameTextBox.Text, @"^[a-zA-Z\s]{2,50}$"))
                    receptionist.Name = nameTextBox.Text;
                else
                    MessageBox.Show("Apni ki elon mask er pola\nName amon kn\nName can have only letters, spaces");
                if (passwordTextBox.Text == confirmPasswordTextBox.Text)
                {
                    if (Regex.IsMatch(passwordTextBox.Text, @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$"))
                        receptionist.Password = passwordTextBox.Text;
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



                if (Regex.IsMatch(passResetCodeTextBox.Text, @"^\d{6}$"))
                    receptionist.PasswordResetCode = passResetCodeTextBox.Text;
                else
                {
                    MessageBox.Show("Password Reset Code Must Be 6 Digit");
                    flag = false;
                }

                if (Regex.IsMatch(emailTextBox.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    receptionist.Email = emailTextBox.Text;
                else
                {
                    MessageBox.Show("Incorrect Email Info");
                    flag = false;
                }

                receptionist.ShiftTime = comboBox1.SelectedItem.ToString();
                receptionist.BloodGroup = bloodGroupDropDownBox.SelectedItem.ToString();

                if (maleradioButton.Checked)
                    receptionist.Gender = maleradioButton.Text;
                else if (femaleRadioButton.Checked)
                    receptionist.Gender = femaleRadioButton.Text;
                else
                    receptionist.Gender = mentalButton.Text;

                string day = daysDropDownBox.SelectedItem.ToString();
                string year = yearDropDownBox.SelectedItem.ToString();
                int monthNum = monthDropDownBox.SelectedIndex + 1;
                string month = monthNum < 10 ? "0" + monthNum : monthNum.ToString();
                if (flag)
                {
                    DOB = $"{day}-{month}-{year}";
                    DOB = DOB.Trim();
                    DateTime newDOB = DateTime.ParseExact(DOB, "dd-MM-yyyy",
                          System.Globalization.CultureInfo.InvariantCulture);
                    receptionist.DateOfBirth = newDOB;
                    ReceptionistController receptionistController = new ReceptionistController();
                    receptionist.Password = BCrypt.Net.BCrypt.HashPassword(receptionist.Password);


                    receptionistController.UpdateReceptionist(receptionist);
                    MessageBox.Show("Updated Succesefully");
                    this.Hide();
                    ReceptionistDashBoardForm gg = new ReceptionistDashBoardForm(receptionist);
                    gg.Show();
                }
            }
            else
                MessageBox.Show("Kire bhai \nFill all Info");
        }
    }
}
