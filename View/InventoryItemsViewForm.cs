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
    internal partial class InventoryItemsViewForm : Form
    {
        Inventory_Manager inventory_Manager;
        public InventoryItemsViewForm(Inventory_Manager inventory_Manager)
        {
            InitializeComponent();
            this.inventory_Manager = inventory_Manager;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void InventoryItemsViewForm_Load(object sender, EventArgs e)
        {
            InventoryItemController ss = new InventoryItemController();
            dataGridView1.DataSource = ss.GetAllInventoryItem();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            InventoryManagerDashBoardForm asd = new InventoryManagerDashBoardForm(inventory_Manager);
            asd.Show();
        }
    }
}
