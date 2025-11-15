using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project.Model
{
    internal class Receptionist:User
    {
        private int receptionistID;
        private string shiftTime;

        public int ReceptionistID
        {
            get {  return receptionistID; }
            set { receptionistID = value; }
        }

        public string ShiftTime
        {
            get { return shiftTime; }
            set { shiftTime = value; }
        }

        public Receptionist() { }

        public Receptionist(string type, string name, string gender, string password,
            string passwordResetCode, DateTime dateOfBirth, string bloodGroup,
            string email, string shiftTime)
            : base(type, name, gender, password, passwordResetCode, dateOfBirth,
                 bloodGroup, email)
        {
            //this.receptionistID = receptionistID;
            this.shiftTime = shiftTime;
        }

    }
}
