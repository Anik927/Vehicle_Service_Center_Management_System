using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Final_Project.Model;

namespace Final_Project.View
{
    internal partial class AdminEditPowerForm : Form
    {
        Admin admin;
        public AdminEditPowerForm(Admin admin)
        {
            InitializeComponent();
            this.admin = admin;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminDashBoardForm adminDashBoardForm = new AdminDashBoardForm(admin);
            adminDashBoardForm.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditCustomerForm editCustomerForm = new EditCustomerForm(admin);
            editCustomerForm.Show();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditMechanicForm em = new EditMechanicForm(admin);
            em.Show();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditInventoryItemsForm ff = new EditInventoryItemsForm(admin);
            ff.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditInventoryManagerForm ll = new EditInventoryManagerForm(admin);
            ll.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditAdminForm hj = new EditAdminForm(admin);
            hj.Show();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditVehicleForm editVehicleForm = new EditVehicleForm(admin);
            editVehicleForm.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditReceptionistForm kli = new EditReceptionistForm(admin);
            kli.Show();
        }
    }
}
