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
    internal partial class ServiceListForm : Form
    {
        ServiceStatusController ss = new ServiceStatusController();
        Customer customer = new Customer();
        int id;
        string schaduleDate, paymentDetails;
        public ServiceListForm(Customer customer)
        {
            InitializeComponent();
            this.customer = customer;
        }

        private void ServiceListForm_Load(object sender, EventArgs e)
        {
            
            dataGridView1.DataSource = ss.GetAllServiceStatus(customer.CustomerID);
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            CustomerDashBoardForm kk = new CustomerDashBoardForm(customer);
            kk.Show();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = dataGridView1.Rows[e.RowIndex];                
                id = Convert.ToInt32(dvr.Cells[0].Value.ToString());
                schaduleDate = dvr.Cells[1].Value.ToString();
                paymentDetails = dvr.Cells[2].Value.ToString();


            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AppointmentController dd = new AppointmentController();
            dd.RemoveAppointment(id);
            MessageBox.Show("Removed");
            dataGridView1.DataSource = ss.GetAllServiceStatus(customer.CustomerID);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AppointmentController dd = new AppointmentController();
            MechanicController mm = new MechanicController();            
            Appointment a = dd.GetAppointmentByID(id);
            Mechanic mechanic = mm.GetMechanicByUserID(mm.GetUserIDByMechanicID(a.MechanicID));
            

            PrintRceipt pr = new PrintRceipt(customer.Name, mechanic.FeePerJob, a.ScheduledDate);

            MessageBox.Show("Printed Succesfully.");

        }
    }
}
