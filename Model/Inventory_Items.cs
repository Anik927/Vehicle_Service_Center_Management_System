using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project.Model
{
    internal class Inventory_Items
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();
        Inventory_Item inventoryItem = new Inventory_Item();

        public void AddInventoryItem(Inventory_Item inventoryItem)
        {
            try
            {
                this.inventoryItem = inventoryItem;

                SqlCommand cmd = sda.GetQuery(
                                "INSERT INTO InventoryItems (ItemName, RemainingNumber) " +
                                "VALUES (@ItemName, @RemainingNumber);");

                cmd.Parameters.AddWithValue("@ItemName", inventoryItem.ItemName);
                cmd.Parameters.AddWithValue("@RemainingNumber", inventoryItem.RemainingNumber);

                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
                cmd.Connection.Close();
            }

            catch (SqlException ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("General error: " + ex.Message);
                throw;
            }
        }

        public void RemoveInventoryItem(int inventoryItemID)
        {
            try
            {
                SqlCommand cmd = sda.GetQuery("DELETE FROM InventoryItems WHERE InventoryItemID = @InventoryItemID;");
                cmd.Parameters.AddWithValue("@InventoryItemID", inventoryItemID);

                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
                cmd.Connection.Close();
            }

            catch (SqlException ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("General error: " + ex.Message);
                throw;
            }
        }

        public List<Inventory_Item> GetAllInventoryItem()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM InventoryItems;");
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Inventory_Item> inventoryItemList = new List<Inventory_Item>();

            using (reader)
            {
                while (reader.Read())
                {
                    Inventory_Item p = new Inventory_Item();
                    p.InventoryItemID = reader.GetInt32(0);
                    p.ItemName = reader.GetString(1);
                    p.RemainingNumber = reader.GetInt32(2);

                    inventoryItemList.Add(p);
                }

                reader.Close();
            }

            cmd.Connection.Close();

            return inventoryItemList;

        }

        public void UpdateInventoryItem(Inventory_Item inventory_Item)
        {
            try
            {
                SqlCommand cmdUser = sda.GetQuery(
                                    "UPDATE InventoryItems SET " +
                                    " ItemName = @ItemName, Remainingnumber = @Remainingnumber "
                                    + "WHERE InventoryItemID = @InventoryItemID");
                cmdUser.Parameters.AddWithValue("@ItemName", inventory_Item.ItemName);
                cmdUser.Parameters.AddWithValue("@Remainingnumber", inventory_Item.RemainingNumber);               
                cmdUser.Parameters.AddWithValue("@InventoryItemID", inventory_Item.InventoryItemID);
                
               
                cmdUser.Connection.Open();
                cmdUser.ExecuteNonQuery();
                cmdUser.Connection.Close();
               

            }

            catch (SqlException ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("General error: " + ex.Message);
                throw;
            }
        }

    }
}
