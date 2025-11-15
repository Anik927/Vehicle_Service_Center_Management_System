using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Final_Project.Model;

namespace Final_Project.Controller
{
    internal class ReceptionistController
    {

        public void AddReceptionist(Receptionist a)
        {
            Receptionists receptionists = new Receptionists();
            receptionists.AddReceptionist(a);
        }

        public Receptionist GetReceptionistByUserID(int userID)
        {
            Receptionists receptionists = new Receptionists();
            return receptionists.GetReceptionistByUserID(userID);
        }
        public void RemoveReceptionist(int userID)
        {
            Receptionists receptionists = new Receptionists();
            receptionists.RemoveReceptionist(userID);
        }

        public List<Receptionist> GetAllReceptionist()
        {
            Receptionists receptionists = new Receptionists();
            return receptionists.GetAllReceptionist();

        }

        public void UpdateReceptionist(Receptionist receptionist)
        {
            Receptionists receptionists = new Receptionists();
            receptionists.UpdateReceptionist(receptionist);
        }

    }
}
