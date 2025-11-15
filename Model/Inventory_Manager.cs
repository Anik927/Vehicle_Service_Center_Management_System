using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project.Model
{
    internal class Inventory_Manager:User
    {
        private int inventoryManagerID;

        public int InventoryManagerID
        {
            get { return inventoryManagerID; }
            set { inventoryManagerID = value; }
        }

        public Inventory_Manager() { }

        public Inventory_Manager(string type, string name, string gender, string password,
            string passwordResetCode, DateTime dateOfBirth, string bloodGroup,
            string email)
            : base(type, name, gender, password, passwordResetCode, dateOfBirth,
                 bloodGroup, email)
        {
            //this.inventoryManagerID = inventoryManagerID;
        }

    }
}
