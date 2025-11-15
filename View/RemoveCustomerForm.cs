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
    public partial class RemoveCustomerForm : Form
    {

        dynamic userType;
        public RemoveCustomerForm(dynamic userType)
        {
            InitializeComponent();
            this.userType = userType;
        }

        private void RemoveCustomerForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void RemoveCustomerForm_Load(object sender, EventArgs e)
        {
            CustomerController customerController = new CustomerController();
            dataGridView1.DataSource = customerController.GetAllCustomer();            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (userType is Admin admin)
            {
                this.Hide();
                AdminAddRemovePowerForm cdf = new AdminAddRemovePowerForm(admin);
                cdf.Show();
            }

            else if (userType is Receptionist receptionist)
            {
                this.Hide();
                ReceptionistAddRemovePowerForm cdf = new ReceptionistAddRemovePowerForm(receptionist);
                cdf.Show();
            }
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

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(userIDTextBox.Text))
                {
                    int userID = int.Parse(userIDTextBox.Text);

                    CustomerController pc = new CustomerController();
                    pc.RemoveCustomer(userID);

                    MessageBox.Show("Customer Removed Succesfully");

                    dataGridView1.DataSource = pc.GetAllCustomer();
                    dataGridView1.Refresh();
                }


            }

            catch (Exception exp)
            {
                MessageBox.Show(exp.StackTrace);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                
                DataGridViewRow dvr = dataGridView1.Rows[e.RowIndex];
                CusIDTextBox.Text = dvr.Cells[0].Value.ToString();
                phoneNumberTextBox.Text = dvr.Cells[1].Value.ToString();
                userIDTextBox.Text = dvr.Cells[2].Value.ToString();
                nameTextBox.Text = dvr.Cells[4].Value.ToString();
                genderTextBox.Text = dvr.Cells[5].Value.ToString();
                passTextBox.Text = dvr.Cells[6].Value.ToString();
                passRCTextBox.Text = dvr.Cells[7].Value.ToString();
                DOBTextBox.Text = dvr.Cells[8].Value.ToString();
                bloodGrpTextBox.Text = dvr.Cells[9].Value.ToString();
                emailTextBox.Text = dvr.Cells[10].Value.ToString();


            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
