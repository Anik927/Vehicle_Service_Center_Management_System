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
using Microsoft.VisualBasic.ApplicationServices;

namespace Final_Project.View
{
    internal partial class EditReceptionistForm : Form
    {
        Admin admin;
        int userID;
        public EditReceptionistForm(Admin admin)
        {
            InitializeComponent();
            this.admin = admin;
        }

        private void EditReceptionistForm_Load(object sender, EventArgs e)
        {
            ReceptionistController ss = new ReceptionistController();
            dataGridView1.DataSource = ss.GetAllReceptionist();
            dataGridView1.Columns["Type"].Visible = false;
            dataGridView1.Columns["Password"].Visible = false;
            dataGridView1.Columns["PasswordResetCode"].Visible = false;
            dataGridView1.Columns["UserID"].DisplayIndex = 0;
            dataGridView1.Columns["ReceptionistID"].DisplayIndex = 1;
            dataGridView1.Columns["Name"].DisplayIndex = 2;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = dataGridView1.Rows[e.RowIndex];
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
            string name = "", gender = "", shiftTime = "", email = "", DOB = "", bloodGroup = "";
            if (!string.IsNullOrWhiteSpace(nameTextBox.Text)
                && !string.IsNullOrWhiteSpace(emailTextBox.Text)
                && (maleradioButton.Checked || femaleRadioButton.Checked || mentalButton.Checked) &&
                ((daysDropDownBox.SelectedIndex != -1
                        && monthDropDownBox.SelectedIndex != -1
                        && yearDropDownBox.SelectedIndex != -1) || (daysDropDownBox.SelectedIndex == -1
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
                    ReceptionistController cc = new ReceptionistController();
                    Receptionist Temp = cc.GetReceptionistByUserID(userID);

                    Temp.Type = "Receptionist";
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

                    else if (daysDropDownBox.SelectedIndex == -1
                        && monthDropDownBox.SelectedIndex == -1
                        && yearDropDownBox.SelectedIndex == -1)
                    {

                    }

                    if (bloodGroupDropDownBox.SelectedIndex != -1)
                    {
                        bloodGroup = bloodGroupDropDownBox.SelectedItem.ToString();
                        Temp.BloodGroup = bloodGroup;
                    }

                    if (comboBox1.SelectedIndex != -1)
                    {
                        shiftTime = comboBox1.SelectedItem.ToString();
                        Temp.ShiftTime = shiftTime;
                    }

                    Temp.Email = email;                    

                    cc.UpdateReceptionist(Temp);
                    MessageBox.Show("Updated");
                    dataGridView1.DataSource = cc.GetAllReceptionist();
                    dataGridView1.Refresh();
                }
            }

            else
                MessageBox.Show("Incomplete Info");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminEditPowerForm cdf = new AdminEditPowerForm(admin);
            cdf.Show();
        }
    }
}
