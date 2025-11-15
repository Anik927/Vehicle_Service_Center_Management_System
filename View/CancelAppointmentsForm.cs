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

namespace Final_Project.View
{
    public partial class CancelAppointmentsForm : Form
    {
        dynamic userType;
        Mechanic mechanic;
        Appointment app = new Appointment();
        public CancelAppointmentsForm(dynamic userType)
        {
            InitializeComponent();
            this.userType = userType;
        }

        private void CancelAppointmentsForm_Load(object sender, EventArgs e)
        {
            AppointmentController appointmentController = new AppointmentController();            
            if (userType is Customer customer)
            {
                dataGridView1.DataSource = appointmentController.GetAllAppointment().Where(c => c.CustomerID == customer.CustomerID).ToList();
                removeButton.Visible = false;
                button12.Visible = false;
                label10.Visible = false;
                comboBox1.Visible = false;
            }
            else
                dataGridView1.DataSource = appointmentController.GetAllAppointment();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (userType is Receptionist receptionist)
            {
                this.Hide();
                ReceptionistDashBoardForm cdf = new ReceptionistDashBoardForm(receptionist);
                cdf.Show();
            }
            
            else if (userType is Admin admin)
            {
                this.Hide();
                AdminAddRemovePowerForm cdf = new AdminAddRemovePowerForm(admin);
                cdf.Show();
            }

            else if (userType is Customer customer)
            {
                this.Hide();
                CustomerDashBoardForm cdf = new CustomerDashBoardForm(customer);
                cdf.Show();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = dataGridView1.Rows[e.RowIndex];
                AppointmenttextBox.Text = dvr.Cells[0].Value.ToString();
                tokenNumberTextBox.Text = dvr.Cells[1].Value.ToString();
                CusIDTextBox.Text = dvr.Cells[2].Value.ToString();
                MecIDTextBox.Text = dvr.Cells[3].Value.ToString();                
                dateTextBox7.Text = dvr.Cells[4].Value.ToString();
                statusTextBox.Text = dvr.Cells[5].Value.ToString();
                createdByTextBox.Text = dvr.Cells[6].Value.ToString();
                
                app.AppointmentID = Convert.ToInt32(AppointmenttextBox.Text);

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            
            try
            {
                if (!string.IsNullOrWhiteSpace(AppointmenttextBox.Text))
                {
                    int appointmentID = int.Parse(AppointmenttextBox.Text);

                    AppointmentController pc = new AppointmentController();
                    pc.RemoveAppointment(appointmentID);

                    MessageBox.Show("Appointment Removed Succesfully");

                    dataGridView1.DataSource = pc.GetAllAppointment();
                    dataGridView1.Refresh();
                }


            }

            catch (Exception exp)
            {
                MessageBox.Show(exp.StackTrace);
            }
        }

        private void rescheduleButton_Click(object sender, EventArgs e)
        {
            string rescheduleDate = "", newAppointmentDate;
            if (!string.IsNullOrWhiteSpace(AppointmenttextBox.Text) && ((daysDropDownBox.SelectedIndex != -1
                && monthDropDownBox.SelectedIndex != -1
                && yearDropDownBox.SelectedIndex != -1) ||
                (daysDropDownBox.SelectedIndex == -1
                && monthDropDownBox.SelectedIndex == -1
                && yearDropDownBox.SelectedIndex == -1)))
            {
                if (daysDropDownBox.SelectedIndex != -1
                        && monthDropDownBox.SelectedIndex != -1
                        && yearDropDownBox.SelectedIndex != -1)
                {
                    
                    string day = daysDropDownBox.SelectedItem.ToString();
                    string year = yearDropDownBox.SelectedItem.ToString();
                    int monthNum = monthDropDownBox.SelectedIndex + 1;
                    string month = monthNum < 10 ? "0" + monthNum : monthNum.ToString();

                    newAppointmentDate = $"{day}-{month}-{year}";
                    newAppointmentDate = newAppointmentDate.Trim();
                    DateTime newAppointmentDate2 = DateTime.ParseExact(newAppointmentDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);

                    int appointmentID = int.Parse(AppointmenttextBox.Text);

                    if (newAppointmentDate2 > DateTime.Now)
                    {
                        
                        DialogResult result = MessageBox.Show
                        (
                            "Are you sure you Reschedule?",
                            "Confirmation",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question
                        );

                        if (result == DialogResult.Yes)
                        {
                            AppointmentController pc = new AppointmentController();
                            pc.RescheduleAppointment(appointmentID, newAppointmentDate2);

                            MessageBox.Show("Appointment Rescheduled Succesfully");

                            dataGridView1.DataSource = pc.GetAllAppointment();
                            dataGridView1.Refresh();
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

            else
                MessageBox.Show("Select a date to Reschedule!!");

        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex != -1)
            {
                string status = comboBox1.SelectedItem.ToString();
                //MessageBox.Show("a"+status+"a");
                AppointmentController ap = new AppointmentController();
                if (!string.IsNullOrWhiteSpace(label3.Text))
                {
                    ap.ChangeAppointmentStatus(status, app.AppointmentID);

                    MessageBox.Show("Status Updated Successfully");

                    dataGridView1.DataSource = (ap.GetAllAppointment());
                    dataGridView1.Refresh();
                }
                else
                    MessageBox.Show("Click A Row To Select");
            }
            else
                MessageBox.Show("Click Status To Select");
        }
    }
}
