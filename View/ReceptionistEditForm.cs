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
    internal partial class ReceptionistEditForm : Form
    {
        Receptionist r = new Receptionist();
        public ReceptionistEditForm(Receptionist r)
        {
            InitializeComponent();
            this.r = r;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditCustomerForm editCustomerForm = new EditCustomerForm(r);
            editCustomerForm.Show();
        }

        private void ReceptionistEditForm_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ReceptionistDashBoardForm ss = new ReceptionistDashBoardForm(r);
            ss.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditMechanicForm em = new EditMechanicForm(r);
            em.Show();
        }
    }
}
