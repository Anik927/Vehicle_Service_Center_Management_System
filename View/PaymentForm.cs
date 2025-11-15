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
using Final_Project.View.DashBoard;

namespace Final_Project.View
{
    internal partial class PaymentForm : Form
    {
        Appointment a = new Appointment();
        dynamic userType;
        public PaymentForm(Appointment a, dynamic userType)
        {
            InitializeComponent();
            this.a = a;
            this.userType = userType;
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            phoneBankingForm jj = new phoneBankingForm(a, userType);
            jj.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
            phoneBankingForm jj = new phoneBankingForm(a, userType);
            jj.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Hide();
            CardBankingForm jj = new CardBankingForm(a, userType);
            jj.Show();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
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
                BookServiceForm cdf = new BookServiceForm(customer,0);
                cdf.Show();
            }
        }
    }
}
