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
    internal partial class EditVehicleForm : Form
    {
        Admin admin;
        VehicleController vehicleController = new VehicleController();
        int a;
        string b, c;
        public EditVehicleForm(Admin admin)
        {
            InitializeComponent();
            this.admin = admin;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminEditPowerForm dd = new AdminEditPowerForm(admin);
            dd.Show();
        }

        private void EditVehicleForm_Load(object sender, EventArgs e)
        {
            
            dataGridView1.DataSource = vehicleController.GetAllVehicle();
            textBox1.Enabled = false;
            textBox2.Enabled = false;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow dvr = dataGridView1.Rows[e.RowIndex];            
            textBox1.Text = dvr.Cells[0].Value.ToString();
            textBox2.Text = dvr.Cells[1].Value.ToString();
            textBox3.Text = dvr.Cells[2].Value.ToString();
            textBox4.Text = dvr.Cells[3].Value.ToString();
            a = Convert.ToInt32(textBox2.Text);
            
        }

        private void rescheduleButton_Click(object sender, EventArgs e)
        {
            b = textBox3.Text;
            c = textBox4.Text;
            Vehicle v = new Vehicle(a, c, b);
            Console.WriteLine(b);
            v.VehicleID = Convert.ToInt32(textBox1.Text);
            VehicleController ll = new VehicleController();
            ll.UpdateVehicle(v);

            dataGridView1.DataSource = vehicleController.GetAllVehicle();
            dataGridView1.Refresh();

        }

        private void removeButton_Click(object sender, EventArgs e)
        {

            VehicleController ll = new VehicleController();
            ll.RemoveVehicle(Convert.ToInt32(textBox1.Text));
            dataGridView1.DataSource = vehicleController.GetAllVehicle();
            dataGridView1.Refresh();
        }
    }
}
