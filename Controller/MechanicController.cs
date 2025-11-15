using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Final_Project.Model;

namespace Final_Project.Controller
{
    internal class MechanicController
    {
        public void AddMechanic(Mechanic a)
        {
            Mechanics mechanics = new Mechanics();
            mechanics.AddMechanic(a);
        }

        public Mechanic GetMechanicByUserID(int userID)
        {
            Mechanics mechanics = new Mechanics();
            return mechanics.GetMechanicByUserID(userID);
        }

        public int SearchMechanic(int userID)
        {
            Mechanics mechanics = new Mechanics();
            return mechanics.SearchMechanic(userID);
        }

        public int GetUserIDByMechanicID(int mechanicID)
        {
            Mechanics mechanics = new Mechanics();
            return mechanics.GetUserIDByMechanicID(mechanicID);
        }

        public void UpdateMechanic(Mechanic mechanic)
        {
            Mechanics mechanics = new Mechanics();
            mechanics.UpdateMechanic(mechanic);
        }
        public void RemoveMechanic(int userID)
        {
            Mechanics mechanics = new Mechanics();
            mechanics.RemoveMechanic(userID);
        }

        public List<Mechanic> GetAllMechanic()
        {
            Mechanics mechanics = new Mechanics();
            return mechanics.GetAllMechanic();
        }

    }
}
