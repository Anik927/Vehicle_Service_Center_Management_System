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
    internal partial class JobListForm : Form
    {
        List<Appointment> appointmentList = new List<Appointment>();
        AppointmentController aa = new AppointmentController();
        Appointment app = new Appointment();
        Mechanic mechanic = new Mechanic();
        public JobListForm(Mechanic mechanic)
        {
            InitializeComponent();
            this.mechanic = mechanic;
        }

        private void JobListForm_Load(object sender, EventArgs e)
        {
            
            appointmentList = (aa.GetAllAppointment()).Where(a=> a.MechanicID == mechanic.MechanicID 
                                && a.Status!="Done" && a.Status != "Canceled").ToList();
            dataGridView1.DataSource = appointmentList;
            dataGridView1.Columns["MechanicID"].Visible = false;
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            MechanicDashBoardForm aa = new MechanicDashBoardForm(mechanic);
            aa.Show();
        }

        private void button1_Click(object sender, EventArgs e)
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

                    dataGridView1.DataSource = (aa.GetAllAppointment()).Where(a => a.MechanicID == mechanic.MechanicID
                                    && a.Status != "Done" && a.Status != "Canceled").ToList();
                    dataGridView1.Refresh();
                }
                else
                    MessageBox.Show("Click A Row To Select");
            }
            else
                MessageBox.Show("Click Status To Select");

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = dataGridView1.Rows[e.RowIndex];
                app.AppointmentID = Convert.ToInt32(dvr.Cells[0].Value.ToString());
                label3.Text = dvr.Cells[0].Value.ToString();

            }
        }
    }
}
