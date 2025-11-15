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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Final_Project.View
{
    public partial class EditMechanicForm : Form
    {
        int userID;
        dynamic userType;
        public EditMechanicForm(dynamic userType)
        {
            InitializeComponent();
            this.userType = userType;
        }

        private void EditMechanicForm_Load(object sender, EventArgs e)
        {
            MechanicController mc = new MechanicController();
            dataGridView1.DataSource = mc.GetAllMechanic();
            dataGridView1.Columns["Type"].Visible = false;
            dataGridView1.Columns["Password"].Visible = false;
            dataGridView1.Columns["PasswordResetCode"].Visible = false;
            dataGridView1.Columns["UserID"].DisplayIndex = 0;
            dataGridView1.Columns["MechanicID"].DisplayIndex = 1;
            dataGridView1.Columns["Name"].DisplayIndex = 2;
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = dataGridView1.Rows[e.RowIndex];
                feePerJobTextBox.Text = dvr.Cells[1].Value.ToString();
                ratingTextBox.Text = dvr.Cells[2].Value.ToString();
                nameTextBox.Text = dvr.Cells[6].Value.ToString();
                emailTextBox.Text = dvr.Cells[12].Value.ToString();
                userID = Convert.ToInt32(dvr.Cells[4].Value.ToString());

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
            string name = "", gender = "", rating = "", feePerJob = "", status = "", phoneNumber = "", email = "", DOB = "", bloodGroup = "";
            if (!string.IsNullOrWhiteSpace(nameTextBox.Text)
                && !string.IsNullOrWhiteSpace(emailTextBox.Text)
                && (maleradioButton.Checked || femaleRadioButton.Checked || mentalButton.Checked) &&
                ((daysDropDownBox.SelectedIndex != -1
                && monthDropDownBox.SelectedIndex != -1
                && yearDropDownBox.SelectedIndex != -1) ||
                (daysDropDownBox.SelectedIndex == -1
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

                if (Regex.IsMatch(ratingTextBox.Text, @"^([0-4](\.\d{1,2})?|5(\.0{1,2})?)$"))
                    rating = ratingTextBox.Text;
                else
                {
                    MessageBox.Show("Incorrect Rating Info");
                    flag = false;
                }
                if (Regex.IsMatch(feePerJobTextBox.Text, @"^(0|[1-9]\d*)(\.\d{1,2})?$"))
                    feePerJob = feePerJobTextBox.Text;
                else
                {
                    MessageBox.Show("Incorrect FeePerJob Info");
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
                    MechanicController cc = new MechanicController();
                    Mechanic temp = cc.GetMechanicByUserID(userID);

                    temp.Type = "Mechanic";
                    temp.Name = name;
                    temp.Gender = gender;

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
                        temp.DateOfBirth = newDOB;
                    }

                    else if (daysDropDownBox.SelectedIndex == -1
                        && monthDropDownBox.SelectedIndex == -1
                        && yearDropDownBox.SelectedIndex == -1)
                    {

                    }

                    if (bloodGroupDropDownBox.SelectedIndex != -1)
                    {
                        bloodGroup = bloodGroupDropDownBox.SelectedItem.ToString();
                        temp.BloodGroup = bloodGroup;
                    }

                    if (statusComboBox.SelectedIndex != -1)
                    {
                        status = statusComboBox.SelectedItem.ToString();
                        temp.Status = status;
                    }

                    temp.Email = email;
                    temp.Rating = Convert.ToSingle(rating);
                    temp.FeePerJob = Convert.ToInt32(feePerJob);                    



                    cc.UpdateMechanic(temp);
                    MessageBox.Show("Updated");
                    dataGridView1.DataSource = cc.GetAllMechanic();
                    dataGridView1.Refresh();
                }
            }

            else
                MessageBox.Show("Incomplete Info");
        }
    }
}
