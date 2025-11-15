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
    internal partial class ReceptionistAddRemovePowerForm : Form
    {
        Receptionist receptionist;
        public ReceptionistAddRemovePowerForm(Receptionist receptionist)
        {
            InitializeComponent();
            this.receptionist = receptionist;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ReceptionistDashBoardForm receptionistDashBoard = new ReceptionistDashBoardForm(receptionist);
            receptionistDashBoard.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddCustomerForm addCustomerForm = new AddCustomerForm(receptionist);
            addCustomerForm.Show();
            
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Hide();
            RemoveCustomerForm removeCustomerForm = new RemoveCustomerForm(receptionist);
            removeCustomerForm.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddMechanicForm addMechanicForm = new AddMechanicForm(receptionist);
            addMechanicForm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            RemoveMechanicForm ss = new RemoveMechanicForm(receptionist);
            ss.Show();
        }

        private void ReceptionistAddRemovePowerForm_Load(object sender, EventArgs e)
        {

        }
    }
}
