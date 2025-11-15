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
    internal partial class UpdateInventoryManagerFrom : Form
    {
        Inventory_Manager inventory_manager;
        public UpdateInventoryManagerFrom(Inventory_Manager inventory_manager)
        {
            InitializeComponent();
            this.inventory_manager = inventory_manager;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            InventoryManagerDashBoardForm dd = new InventoryManagerDashBoardForm(inventory_manager);
            dd.Show();
        }

        private void UpdateInventoryManager_Load(object sender, EventArgs e)
        {
            nameTextBox.Text = inventory_manager.Name;
            if (inventory_manager.Gender == "Male")
                maleradioButton.Checked = true;
            else if (inventory_manager.Gender == "Female")
                femaleRadioButton.Checked = true;
            else
                mentalButton.Checked = true;
            passwordTextBox.Text = "**********";
            passResetCodeTextBox.Text = inventory_manager.PasswordResetCode;
            emailTextBox.Text = inventory_manager.Email;            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string DOB = "";
            if (!string.IsNullOrWhiteSpace(nameTextBox.Text) && !string.IsNullOrWhiteSpace(passwordTextBox.Text) && !string.IsNullOrWhiteSpace(confirmPasswordTextBox.Text)
                && !string.IsNullOrWhiteSpace(passResetCodeTextBox.Text) && !string.IsNullOrWhiteSpace(emailTextBox.Text)
                && (maleradioButton.Checked || femaleRadioButton.Checked || mentalButton.Checked)
                && daysDropDownBox.SelectedIndex != -1 && monthDropDownBox.SelectedIndex != -1 && yearDropDownBox.SelectedIndex != -1
                && bloodGroupDropDownBox.SelectedIndex != -1)
            {
                if (Regex.IsMatch(nameTextBox.Text, @"^[a-zA-Z\s]{2,50}$"))
                    inventory_manager.Name = nameTextBox.Text;
                else
                    MessageBox.Show("Apni ki elon mask er pola\nName amon kn\nName can have only letters, spaces");
                if (passwordTextBox.Text == confirmPasswordTextBox.Text)
                {
                    if (Regex.IsMatch(passwordTextBox.Text, @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$"))
                        inventory_manager.Password = passwordTextBox.Text;
                    else
                        MessageBox.Show("Password must have at least one letter, one number, and 6+ characters.");
                }
                else
                    MessageBox.Show("Kire Bhai\nKana naki\nPassword Doesn't Match");



                if (Regex.IsMatch(passResetCodeTextBox.Text, @"^\d{6}$"))
                    inventory_manager.PasswordResetCode = passResetCodeTextBox.Text;
                else
                    MessageBox.Show("Password Reset Code Must Be 6 Digit");

                if (Regex.IsMatch(emailTextBox.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    inventory_manager.Email = emailTextBox.Text;
                else
                    MessageBox.Show("Incorrect Email Info");

                inventory_manager.BloodGroup = bloodGroupDropDownBox.SelectedItem.ToString();

                if (maleradioButton.Checked)
                    inventory_manager.Gender = maleradioButton.Text;
                else if (femaleRadioButton.Checked)
                    inventory_manager.Gender = femaleRadioButton.Text;
                else
                    inventory_manager.Gender = mentalButton.Text;                

                string day = daysDropDownBox.SelectedItem.ToString();
                string year = yearDropDownBox.SelectedItem.ToString();
                int monthNum = monthDropDownBox.SelectedIndex + 1;
                string month = monthNum < 10 ? "0" + monthNum : monthNum.ToString();

                DOB = $"{day}-{month}-{year}";
                DOB = DOB.Trim();
                DateTime newDOB = DateTime.ParseExact(DOB, "dd-MM-yyyy",
                      System.Globalization.CultureInfo.InvariantCulture);
                inventory_manager.DateOfBirth = newDOB;

                InventoryManagerController inventoryManagerController = new InventoryManagerController();
                inventory_manager.Password = BCrypt.Net.BCrypt.HashPassword(inventory_manager.Password);
                inventoryManagerController.UpdateInventoryManager(inventory_manager);
                MessageBox.Show("Updated Succesefully");
                this.Hide();
                InventoryManagerDashBoardForm inventoryManagerDash = new InventoryManagerDashBoardForm(inventory_manager);
                inventoryManagerDash.Show();

            }
            else
                MessageBox.Show("Kire bhai \nFill all Info");

                       
        }
    }
}
