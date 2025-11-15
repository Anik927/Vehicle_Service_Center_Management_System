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
    internal partial class RemoveVehicleForm : Form
    {
        Admin admin;
        public RemoveVehicleForm(Admin admin)
        {
            InitializeComponent();
            this.admin = admin;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void RemoveVehicleForm_Load(object sender, EventArgs e)
        {
            VehicleController aa = new VehicleController();
            dataGridView1.DataSource = aa.GetAllVehicle();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminAddRemovePowerForm cdf = new AdminAddRemovePowerForm(admin);
            cdf.Show();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.Red;
            btn.ForeColor = Color.White;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.LightGray;
            btn.ForeColor = Color.Black;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {

                DataGridViewRow dvr = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = dvr.Cells[0].Value.ToString();
                textBox2.Text = dvr.Cells[1].Value.ToString();
                textBox3.Text = dvr.Cells[2].Value.ToString();
                textBox4.Text = dvr.Cells[3].Value.ToString();                
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    int vehicleID = int.Parse(textBox1.Text);

                    VehicleController pc = new VehicleController();
                    pc.RemoveVehicle(vehicleID);

                    MessageBox.Show("Vehicle Removed Succesfully");

                    dataGridView1.DataSource = pc.GetAllVehicle();
                    dataGridView1.Refresh();
                }


            }

            catch (Exception exp)
            {
                MessageBox.Show(exp.StackTrace);
            }
        }
    }
}
