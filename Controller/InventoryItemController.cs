using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Final_Project.Model;

namespace Final_Project.Controller
{
    internal class InventoryItemController
    {
        public void AddInventoryItem(Inventory_Item inventoryItem)
        {
            Inventory_Items inventory_Items = new Inventory_Items();
            inventory_Items.AddInventoryItem(inventoryItem);
        }

        public void UpdateInventoryItem(Inventory_Item inventory_Item)
        {
            Inventory_Items inventory_Items = new Inventory_Items();
            inventory_Items.UpdateInventoryItem(inventory_Item);
        }

        public void RemoveInventoryItem(int inventoryItemID)
        {
            Inventory_Items inventory_Items = new Inventory_Items();
            inventory_Items.RemoveInventoryItem(inventoryItemID);
        }

        public List<Inventory_Item> GetAllInventoryItem()
        {
            Inventory_Items inventory_Items = new Inventory_Items();
            return inventory_Items.GetAllInventoryItem();
        }

    }
}
