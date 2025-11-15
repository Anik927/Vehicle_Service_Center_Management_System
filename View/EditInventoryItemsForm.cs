using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Final_Project.Controller;
using Final_Project.Model;

namespace Final_Project.View
{
    public partial class EditInventoryItemsForm : Form
    {
        dynamic userType;
        int inventoryID,num;
        string itemName;
        public EditInventoryItemsForm(dynamic userType)
        {
            InitializeComponent();
            this.userType = userType;
        }

        private void EditInventoryItemsForm_Load(object sender, EventArgs e)
        {
            InventoryItemController itc = new InventoryItemController();
            dataGridView1.DataSource = itc.GetAllInventoryItem();

            if (userType is Mechanic)
            {
                removeButton.Hide();
                rescheduleButton.Hide();
                textBox1.Enabled = false;
                textBox2.Enabled = false;
            }

            else
            {
                label3.Hide();
                textBox3.Hide();
                button1.Hide();
            }
           
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (userType is Admin admin)
            {
                this.Hide();
                AdminAddRemovePowerForm cdf = new AdminAddRemovePowerForm(admin);
                cdf.Show();
            }

            else if (userType is Inventory_Manager im)
            {
                this.Hide();
                InventoryManagerDashBoardForm cdf = new InventoryManagerDashBoardForm(im);
                cdf.Show();
            }

            else if (userType is Mechanic m)
            {
                this.Hide();
                MechanicDashBoardForm cdf = new MechanicDashBoardForm(m);
                cdf.Show();
            }
        }

        private void removeButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                
                InventoryItemController pc = new InventoryItemController();
                pc.RemoveInventoryItem(inventoryID);

                MessageBox.Show("Inventory Item Removed Succesfully");

                dataGridView1.DataSource = pc.GetAllInventoryItem();
                dataGridView1.Refresh();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow dvr = dataGridView1.Rows[e.RowIndex];
                inventoryID = Convert.ToInt32(dvr.Cells[0].Value.ToString());
                textBox1.Text = dvr.Cells[1].Value.ToString();
                textBox2.Text = dvr.Cells[2].Value.ToString();
                itemName = textBox1.Text;
                num = Convert.ToInt32(textBox2.Text);
            }
        }

        private void removeButton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.Lime;
            btn.ForeColor = Color.Black;
        }

        private void removeButton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.LightGray;
            btn.ForeColor = Color.Black;
        }

        private void rescheduleButton_Click(object sender, EventArgs e)
        {
            Inventory_Item a = new Inventory_Item();
            a.InventoryItemID = inventoryID;
            bool flag = true;
            if(Regex.IsMatch(textBox1.Text, @"^[A-Za-z0-9 _-]{2,50}$"))
                a.ItemName = textBox1.Text;
            else
            {
                flag = false;
                MessageBox.Show("Invalid Name Input");
            }
            if (Regex.IsMatch(textBox2.Text, @"^\d+$"))
            {
                a.RemainingNumber = Convert.ToInt32(textBox2.Text);
                Console.WriteLine("RN:" + a.RemainingNumber);
            }
            else
            {
                flag = false;
                MessageBox.Show("Invalid Quantity Input");
            }
            if (flag)
            {
                InventoryItemController bn = new InventoryItemController();
                bn.UpdateInventoryItem(a);
                MessageBox.Show("Updated Successfully");
                dataGridView1.DataSource = bn.GetAllInventoryItem();
                dataGridView1.Refresh();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Regex.IsMatch(textBox3.Text, @"^\d+$"))
            {
                Inventory_Item a = new Inventory_Item();
                int newNum = Convert.ToInt32(textBox3.Text);
                if (newNum < num)
                {
                    a.RemainingNumber = num - newNum;
                    //Console.WriteLine("RN:" + a.RemainingNumber);
                    a.InventoryItemID = inventoryID;
                    a.ItemName = itemName;

                    InventoryItemController bn = new InventoryItemController();
                    bn.UpdateInventoryItem(a);
                    MessageBox.Show("Updated Successfully");
                    dataGridView1.DataSource = bn.GetAllInventoryItem();
                    dataGridView1.Refresh();
                }
                else
                    MessageBox.Show("Not Enough Parts");
            }
            else
            {
                
                MessageBox.Show("Invalid Quantity Input");
            }
        }
    }
}
