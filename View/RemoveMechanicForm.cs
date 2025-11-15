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
    public partial class RemoveMechanicForm : Form
    {
        dynamic userType;
        public RemoveMechanicForm(dynamic userType)
        {
            InitializeComponent();
            this.userType = userType;
        }

        private void RemoveCustomerForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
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

        private void RemoveMechanicForm_Load(object sender, EventArgs e)
        {
            MechanicController mechanicController = new MechanicController();
            dataGridView1.DataSource = mechanicController.GetAllMechanic();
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

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(userIDTextBox.Text))
                {
                    int userID = int.Parse(userIDTextBox.Text);

                    MechanicController pc = new MechanicController();
                    pc.RemoveMechanic(userID);

                    MessageBox.Show("Mechanic Removed Succesfully");

                    dataGridView1.DataSource = pc.GetAllMechanic();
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
                MechanicIDTextBox.Text = dvr.Cells[0].Value.ToString();
                feeperjobtextBox2.Text = dvr.Cells[1].Value.ToString();
                ratingTextBox.Text = dvr.Cells[2].Value.ToString();
                statustextBox1.Text = dvr.Cells[3].Value.ToString();
                userIDTextBox.Text = dvr.Cells[4].Value.ToString();
                //genderTextBox.Text = dvr.Cells[5].Value.ToString();
                nameTextBox.Text = dvr.Cells[6].Value.ToString();
                genderTextBox.Text = dvr.Cells[7].Value.ToString();
                passTextBox.Text = dvr.Cells[8].Value.ToString();
                passRCTextBox.Text = dvr.Cells[9].Value.ToString();
                DOBTextBox.Text = dvr.Cells[10].Value.ToString();
                bloodGrpTextBox.Text = dvr.Cells[11].Value.ToString();
                emailTextBox.Text = dvr.Cells[12].Value.ToString();


            }
        }

        private void passTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
