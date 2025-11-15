using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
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
    public partial class EditCustomerForm : Form
    {
        int userID;
        dynamic userType;
        public EditCustomerForm(dynamic userType)
        {
            InitializeComponent();
            this.userType = userType;
        }

        private void EditCustomerForm_Load(object sender, EventArgs e)
        {
            CustomerController customerController = new CustomerController();
            dataGridView1.DataSource = customerController.GetAllCustomer();
            dataGridView1.Columns["Type"].Visible = false;
            dataGridView1.Columns["Password"].Visible = false;
            dataGridView1.Columns["PasswordResetCode"].Visible = false;
            dataGridView1.Columns["UserID"].DisplayIndex= 0;
            dataGridView1.Columns["CustomerID"].DisplayIndex = 1;
            dataGridView1.Columns["Name"].DisplayIndex = 2;

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = dataGridView1.Rows[e.RowIndex];
                phoneNumberTextBox.Text = dvr.Cells[1].Value.ToString();
                nameTextBox.Text = dvr.Cells[4].Value.ToString();
                emailTextBox.Text = dvr.Cells[10].Value.ToString();
                userID = Convert.ToInt32(dvr.Cells[2].Value.ToString());

                string gender = dataGridView1.CurrentRow.Cells["Gender"].Value.ToString();

                if (gender == "Male")
                    maleradioButton.Checked = true; 
                else if (gender == "Female")
                    femaleRadioButton.Checked = true;
                else
                    mentalButton.Checked = true;                                

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool flag = true;
            string name = "", gender = "", phoneNumber = "", email = "", DOB = "", bloodGroup = "";
            if (!string.IsNullOrWhiteSpace(nameTextBox.Text)&& !string.IsNullOrWhiteSpace(phoneNumberTextBox.Text)
                && !string.IsNullOrWhiteSpace(emailTextBox.Text)
                && (maleradioButton.Checked || femaleRadioButton.Checked || mentalButton.Checked)&&
                ((daysDropDownBox.SelectedIndex != -1
                        && monthDropDownBox.SelectedIndex != -1
                        && yearDropDownBox.SelectedIndex != -1)||(daysDropDownBox.SelectedIndex == -1
                        && monthDropDownBox.SelectedIndex == -1
                        && yearDropDownBox.SelectedIndex == -1)))
            {
                if (Regex.IsMatch(nameTextBox.Text, @"^[a-zA-Z\s]{2,50}$"))
                    name = nameTextBox.Text;
                else
                {
                    MessageBox.Show("Apni ki elon mask er pola\nName amon kn\nName can have only letters, spaces");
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
                
                if (maleradioButton.Checked)
                    gender = maleradioButton.Text;
                else if (femaleRadioButton.Checked)
                    gender = femaleRadioButton.Text;
                else
                    gender = mentalButton.Text;

                
                if (flag)
                {
                    CustomerController cc = new CustomerController();
                    Customer Temp = cc.GetCustomerByUserID(userID);

                    Temp.Type = "Customer"; 
                    Temp.Name = name;
                    Temp.Gender = gender;
                    
                    if (daysDropDownBox.SelectedIndex != -1 
                        && monthDropDownBox.SelectedIndex != -1 
                        && yearDropDownBox.SelectedIndex != -1)
                    {
                        string day = daysDropDownBox.SelectedItem.ToString();
                        string year = yearDropDownBox.SelectedItem.ToString();
                        int monthNum = monthDropDownBox.SelectedIndex + 1;
                        string month = monthNum < 10 ? "0" + monthNum : monthNum.ToString();

                        DOB = $"{day}-{month}-{year}";
                        DOB = DOB.Trim();
                        DateTime newDOB = DateTime.ParseExact(DOB, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        Temp.DateOfBirth = newDOB;
                    }
                    
                    else if(daysDropDownBox.SelectedIndex == -1
                        && monthDropDownBox.SelectedIndex == -1
                        && yearDropDownBox.SelectedIndex == -1)
                    {

                    }                    

                    if (bloodGroupDropDownBox.SelectedIndex != -1)
                    {
                        bloodGroup = bloodGroupDropDownBox.SelectedItem.ToString();
                        Temp.BloodGroup = bloodGroup;
                    }                        
                    Temp.Email = email;
                    Temp.PhoneNumber = phoneNumber;                    

                    cc.UpdateCustomer(Temp);
                    MessageBox.Show("Updated");
                    dataGridView1.DataSource = cc.GetAllCustomer();
                    dataGridView1.Refresh();
                }
            }

            else
                MessageBox.Show("Incomplete Info");

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (userType is Admin admin)
            {
                this.Hide();
                AdminEditPowerForm cdf = new AdminEditPowerForm(admin);
                cdf.Show();
            }

            else if (userType is Receptionist receptionist)
            {
                this.Hide();
                ReceptionistEditForm cdf = new ReceptionistEditForm(receptionist);
                cdf.Show();
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
