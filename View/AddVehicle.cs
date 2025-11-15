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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Final_Project.View
{
    internal partial class AddVehicle : Form
    {
        Admin admin;
        public AddVehicle(Admin admin)
        {
            InitializeComponent();
            this.admin = admin;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminAddRemovePowerForm cdf = new AdminAddRemovePowerForm(admin);
            cdf.Show();
            
        }

        private void AddVehicle_Load(object sender, EventArgs e)
        {
            CustomerController c = new CustomerController();
            List<Customer> list = c.GetAllCustomer();

            comboBox.DataSource = list.Select(cc => new { Display = $"{cc.CustomerID} -> {cc.Name}", Value = cc.CustomerID }).ToList();
            comboBox.DisplayMember = "Display";
            comboBox.ValueMember = "Value";

        }

        private void createCustomerButton_Click(object sender, EventArgs e)
        {
            int customerID = (int)comboBox.SelectedValue;
            Console.WriteLine(customerID);
            string licensePlate = passwordtextBox.Text;
            string model = confirmPasswordTextBox.Text;

            Vehicle vehicle = new Vehicle(customerID,licensePlate,model);
            VehicleController v = new VehicleController();
            v.AddVehicle(vehicle);

            this.Hide();
            MessageBox.Show("Vehicale Added Succesfully");
            AdminAddRemovePowerForm ll = new AdminAddRemovePowerForm(admin);
            ll.Show();

        }
    }
}
