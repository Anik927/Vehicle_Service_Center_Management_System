using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project.Model
{
    internal class Inventory_Item
    {
        private int inventoryItemID;
        private string itemName;
        private int remainingNumber;

        public int InventoryItemID
        {
            get { return inventoryItemID; }
            set { inventoryItemID = value; }
        }

        public string ItemName
        {
            get { return itemName; }
            set { itemName = value; }
        }

        public int RemainingNumber
        {
            get { return remainingNumber; }
            set { remainingNumber = value; }
        }

        public Inventory_Item() { }
        
        public Inventory_Item(int inventoryItemID, string itemName, int remainingNumber)
        {
            this.inventoryItemID = inventoryItemID;
            this.itemName = itemName;
            this.remainingNumber = remainingNumber;
        }
            

    }
}
