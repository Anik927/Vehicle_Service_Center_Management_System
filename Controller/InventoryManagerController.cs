using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Final_Project.Model;

namespace Final_Project.Controller
{
    internal class InventoryManagerController
    {
        public void AddInventory_Manager(Inventory_Manager a)
        {
            Inventory_Managers inventory_Managers = new Inventory_Managers();
            inventory_Managers.AddInventory_Manager(a);
        }

        public Inventory_Manager GetInventoryManagerByUserID(int userID)
        {
            Inventory_Managers inventory_Managers = new Inventory_Managers();
            return inventory_Managers.GetInventoryManagerByUserID(userID); 
        }
        public List<Inventory_Manager> GetAllInventory_Manager()
        {

            Inventory_Managers inventory_Managers = new Inventory_Managers();
            return inventory_Managers.GetAllInventory_Manager();
        }

        public void RemoveInventoryManager(int userID)
        {
            Inventory_Managers inventory_Managers = new Inventory_Managers();
            inventory_Managers.RemoveInventoryManager(userID);
        }

        public void UpdateInventoryManager(Inventory_Manager inventory_Manager)
        {
            Inventory_Managers inventory_Managers = new Inventory_Managers();
            inventory_Managers.UpdateInventoryManager(inventory_Manager);
        }

    }
}
