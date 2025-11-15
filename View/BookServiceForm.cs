using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Final_Project.Controller;
using Final_Project.Model;

namespace Final_Project.View.DashBoard
{
    internal partial class BookServiceForm : Form
    {
        dynamic userType;
        int userID;
        public BookServiceForm(dynamic userType,int userID)
        {
            InitializeComponent();
            this.userType = userType;
            
            this.userID = userID;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = dataGridView1.Rows[e.RowIndex];
                MechanicIDTextBox.Text = dvr.Cells[0].Value.ToString();
                feeperjobtextBox2.Text = dvr.Cells[1].Value.ToString();
                ratingTextBox.Text = dvr.Cells[2].Value.ToString();
                statustextBox1.Text = dvr.Cells[3].Value.ToString();
                userIDTextBox.Text = dvr.Cells[4].Value.ToString();
                //genderTextBox.Text = dvr.Cells[5].Value.ToString();
                nameTextBox.Text = dvr.Cells[6].Value.ToString();               
            }
        }

        private void CustomerBookServiceForm_Load(object sender, EventArgs e)
        {
            MechanicController mechanicController = new MechanicController();
            dataGridView1.DataSource = (mechanicController.GetAllMechanic()).Where(c => c.Status == "Available").ToList();
            dataGridView1.Columns["Password"].Visible = false;
            dataGridView1.Columns["PasswordResetCode"].Visible = false;            
            dataGridView1.Columns["Email"].Visible = false;
            dataGridView1.Columns["type"].Visible = false;
            dataGridView1.Columns["DateOfBirth"].Visible = false;
            dataGridView1.Columns["BloodGroup"].Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            string appointmentDate = "";
            if (!string.IsNullOrWhiteSpace(userIDTextBox.Text) && !string.IsNullOrWhiteSpace(MechanicIDTextBox.Text) && !string.IsNullOrWhiteSpace(nameTextBox.Text)
                && !string.IsNullOrWhiteSpace(ratingTextBox.Text) && !string.IsNullOrWhiteSpace(statustextBox1.Text)
                && !string.IsNullOrWhiteSpace(feeperjobtextBox2.Text) && daysDropDownBox.SelectedIndex != -1 && monthDropDownBox.SelectedIndex != -1 && yearDropDownBox.SelectedIndex != -1)
            {
                string day = daysDropDownBox.SelectedItem.ToString();
                string year = yearDropDownBox.SelectedItem.ToString();
                int monthNum = monthDropDownBox.SelectedIndex + 1;
                string month = monthNum < 10 ? "0" + monthNum : monthNum.ToString();

                appointmentDate = $"{day}-{month}-{year}";
                appointmentDate = appointmentDate.Trim();

                DateTime newAppointmentDate = DateTime.ParseExact(appointmentDate, "dd-MM-yyyy",
                              System.Globalization.CultureInfo.InvariantCulture);
                if (newAppointmentDate>DateTime.Now)
                {
                    if (userType is Customer oldCustomer)
                    {
                        customer = oldCustomer;
                    }

                    else if (userType is Receptionist || userType is Admin)
                    {
                        CustomerController cc = new CustomerController();
                        customer = cc.GetCustomerByUserID(userID);
                        Console.WriteLine(customer == null ? "Customer is null" : "Customer OK");

                    }
                    

                    Appointment a = new Appointment(customer.CustomerID, Convert.ToInt32(MechanicIDTextBox.Text), newAppointmentDate, "Pending", customer.UserID);                                        
                    DialogResult result = MessageBox.Show
                    (
                        "Are you sure you want to Book?",
                        "Confirmation",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (result == DialogResult.Yes)
                    {
                        MessageBox.Show("Okie then \nLet's Complete The payment");                        
                        PaymentForm paymentForm = new PaymentForm(a, userType);
                        paymentForm.Show();
                        this.Hide();                        
                    }
                    else
                    {
                        MessageBox.Show("Okiee");                                      
                    }
                }
                else
                    MessageBox.Show("Time Machine na aita\nInvalid Date");



            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (userType is Receptionist receptionist)
            {
                this.Hide();
                ReceptionistDashBoardForm cdf = new ReceptionistDashBoardForm(receptionist);
                cdf.Show();
            }

            else if (userType is Customer customer)
            {
                this.Hide();
                CustomerDashBoardForm cdf = new CustomerDashBoardForm(customer);
                cdf.Show();
            }
                
            else if (userType is Admin admin)
            {
                this.Hide();
                AdminDashBoardForm cdf = new AdminDashBoardForm(admin);
                cdf.Show();
            }
        }
    }
}
