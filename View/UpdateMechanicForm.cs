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
    internal partial class UpdateMechanicForm : Form
    {
        Mechanic mechanic = new Mechanic();
        public UpdateMechanicForm(Mechanic mechanic)
        {
            InitializeComponent();
            this.mechanic = mechanic;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            MechanicDashBoardForm cdbf = new MechanicDashBoardForm(mechanic);
            cdbf.Show();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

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

        private void UpdateMechanicForm_Load(object sender, EventArgs e)
        {
            nameTextBox.Text = mechanic.Name;
            if (mechanic.Gender == "Male")
                maleradioButton.Checked = true;
            else if (mechanic.Gender == "Female")
                femaleRadioButton.Checked = true;
            else
                mentalButton.Checked = true;
            passwordTextBox.Text = "**********";
            passResetCodeTextBox.Text = mechanic.PasswordResetCode;
            emailTextBox.Text = mechanic.Email;
            ratingtextBox1.Text =mechanic.Rating.ToString();
            feeperjobtextBox2.Text = mechanic.FeePerJob.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string DOB = "";

            if (!string.IsNullOrWhiteSpace(nameTextBox.Text) && !string.IsNullOrWhiteSpace(passwordTextBox.Text) && !string.IsNullOrWhiteSpace(confirmPasswordTextBox.Text)
                && !string.IsNullOrWhiteSpace(passResetCodeTextBox.Text) && !string.IsNullOrWhiteSpace(emailTextBox.Text)
                && comboBox1.SelectedIndex != -1 && (maleradioButton.Checked || femaleRadioButton.Checked || mentalButton.Checked)
                && daysDropDownBox.SelectedIndex != -1 && monthDropDownBox.SelectedIndex != -1 && yearDropDownBox.SelectedIndex != -1
                && bloodGroupDropDownBox.SelectedIndex != -1 && !string.IsNullOrWhiteSpace(ratingtextBox1.Text) && !string.IsNullOrWhiteSpace(feeperjobtextBox2.Text))
            {


                if (Regex.IsMatch(nameTextBox.Text, @"^[a-zA-Z\s]{2,50}$"))
                    mechanic.Name = nameTextBox.Text;
                else
                    MessageBox.Show("Apni ki elon mask er pola\nName amon kn\nName can have only letters, spaces");
                if (passwordTextBox.Text == confirmPasswordTextBox.Text)
                {
                    if (Regex.IsMatch(passwordTextBox.Text, @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$"))
                        mechanic.Password = passwordTextBox.Text;
                    else
                        MessageBox.Show("Password must have at least one letter, one number, and 6+ characters.");
                }
                else
                    MessageBox.Show("Kire Bhai\nKana naki\nPassword Doesn't Match");



                if (Regex.IsMatch(passResetCodeTextBox.Text, @"^\d{6}$"))
                    mechanic.PasswordResetCode = passResetCodeTextBox.Text;
                else
                    MessageBox.Show("Password Reset Code Must Be 6 Digit");

                if (Regex.IsMatch(emailTextBox.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    mechanic.Email = emailTextBox.Text;
                else
                    MessageBox.Show("Incorrect Email Info");

                if (Regex.IsMatch(ratingtextBox1.Text, @"^([0-4](\.\d{1,2})?|5(\.0{1,2})?)$"))
                    mechanic.Rating = Convert.ToSingle(ratingtextBox1.Text);
                else
                    MessageBox.Show("Incorrect Rating Info");

                if (Regex.IsMatch(feeperjobtextBox2.Text, @"^(0|[1-9]\d*)(\.\d{1,2})?$"))
                    mechanic.FeePerJob = int.Parse(feeperjobtextBox2.Text);
                else
                    MessageBox.Show("Incorrect FeePerJob Info");

                mechanic.BloodGroup = bloodGroupDropDownBox.SelectedItem.ToString();
                mechanic.Status = comboBox1.SelectedItem.ToString();

                if (maleradioButton.Checked)
                    mechanic.Gender = maleradioButton.Text;
                else if (femaleRadioButton.Checked)
                    mechanic.Gender = femaleRadioButton.Text;
                else
                    mechanic.Gender = mentalButton.Text;

                string day = daysDropDownBox.SelectedItem.ToString();
                string year = yearDropDownBox.SelectedItem.ToString();
                int monthNum = monthDropDownBox.SelectedIndex + 1;
                string month = monthNum < 10 ? "0" + monthNum : monthNum.ToString();

                DOB = $"{day}-{month}-{year}";
                DOB = DOB.Trim();
                DateTime newDOB = DateTime.ParseExact(DOB, "dd-MM-yyyy",
                      System.Globalization.CultureInfo.InvariantCulture);
                mechanic.DateOfBirth = newDOB;
                MechanicController me = new MechanicController();
                mechanic.Password = BCrypt.Net.BCrypt.HashPassword(mechanic.Password);


                me.UpdateMechanic(mechanic);
                MessageBox.Show("Updated Succesefully");
                this.Hide();
                MechanicDashBoardForm gg = new MechanicDashBoardForm(mechanic);
                gg.Show();
            }
            else
                MessageBox.Show("Kire bhai \nFill all Info");
        }

        private void nameTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
