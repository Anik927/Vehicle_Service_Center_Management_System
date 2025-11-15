using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project.Model
{
    internal class Mechanic:User
    {
        private int mechanicID;
        private float rating;
        private string status;
        private int feePerJob;

        public int MechanicID
        {
            get { return mechanicID; }
            set { mechanicID = value; }
        }

        public int FeePerJob
        {
            get { return feePerJob; }
            set { feePerJob = value; }
        }

        public float Rating
        {
            get { return rating; }
            set { rating = value; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        public Mechanic() { }

        public Mechanic(string type, string name, string gender, string password,
            string passwordResetCode, DateTime dateOfBirth, string bloodGroup,
            string email, float rating, string status, int feePerJob)
            :base(type, name, gender, password, passwordResetCode, dateOfBirth,
                 bloodGroup, email)
        {
            //this.mechanicID = mechanicID;
            this.rating = rating;
            this.status = status;
            this.feePerJob = feePerJob;
        }

    }
}
