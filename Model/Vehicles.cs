using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_Project.Model
{
    internal class Vehicles
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void AddVehicle(Vehicle vehicle)
        {
            try
            {
                SqlCommand cmd = sda.GetQuery("INSERT INTO Vehicle VALUES(@CustomerID, @LicensePlate, @Model)");
                cmd.Parameters.AddWithValue("@CustomerID", vehicle.CustomerID);
                cmd.Parameters.AddWithValue("@LicensePlate", vehicle.LicensePlate);
                cmd.Parameters.AddWithValue("@Model", vehicle.Model);

                cmd.Connection.Open();
                int newUserID = Convert.ToInt32(cmd.ExecuteScalar());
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

        public void RemoveVehicle(int vehicleID)
        {
            try
            {
                SqlCommand cmd = sda.GetQuery("DELETE FROM Vehicle WHERE vehicleID = @VehicleID;");
                cmd.Parameters.AddWithValue("@VehicleID", vehicleID);

                MessageBox.Show("Deleted");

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

        public void UpdateVehicle(Vehicle v)
        {
            try
            {
                SqlCommand cmdUser = sda.GetQuery(
                                    "UPDATE Vehicle SET " +
                                    " LicensePlate = @LicensePlate, Model = @Model "
                                    + "WHERE VehicleID = @VehicleID");
                cmdUser.Parameters.AddWithValue("@LicensePlate", v.LicensePlate);
                cmdUser.Parameters.AddWithValue("@Model", v.Model);                
                cmdUser.Parameters.AddWithValue("@VehicleID", v.VehicleID);

                MessageBox.Show("Updated");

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

        public List<Vehicle> GetAllVehicle()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Vehicle;");
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Vehicle> vehicleList = new List<Vehicle>();

            using (reader)
            {
                while (reader.Read())
                {
                    Vehicle p = new Vehicle();
                    p.VehicleID = reader.GetInt32(0);
                    p.CustomerID = reader.GetInt32(1);
                    p.LicensePlate = reader.GetString(2);
                    p.Model = reader.GetString(3);

                    vehicleList.Add(p);
                }

                reader.Close();
            }

            cmd.Connection.Close();

            return vehicleList;

        }

    }
}
