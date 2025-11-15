using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project.Model
{
    internal class Vehicle
    {
        private int vehicleID;
        private int customerID;
        private string licensePlate;
        private string model;

        public int VehicleID
        {
            get { return vehicleID; }
            set { vehicleID = value; }
        }

        public int CustomerID
        {
            get { return customerID; }
            set { customerID = value; }
        }

        public string LicensePlate
        {
            get { return licensePlate; }
            set { licensePlate = value; }
        }

        public string Model
        {
            get { return model; }
            set { model = value; }
        }

        public Vehicle() { }

        public Vehicle(int customerID, 
            string licensePlate,string model) 
        {
            //this.vehicleID = vehicleID;
            this.customerID = customerID;
            this.licensePlate = licensePlate;
            this.model = model;
        }

    }
}
