using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Final_Project.Model;

namespace Final_Project.Controller
{
    internal class VehicleController
    {
        public void AddVehicle(Vehicle vehicle)
        {
            Vehicles vehicles = new Vehicles();
            vehicles.AddVehicle(vehicle);
        }

        public void RemoveVehicle(int vehicleID)
        {
            Vehicles vehicles = new Vehicles();
            vehicles.RemoveVehicle(vehicleID);
        }

        public void UpdateVehicle(Vehicle v)
        {
            Vehicles vehicles = new Vehicles();
            vehicles.UpdateVehicle(v);
        }


        public List<Vehicle> GetAllVehicle()
        {
            Vehicles vehicles = new Vehicles();
            return vehicles.GetAllVehicle();
        }

    }
}
