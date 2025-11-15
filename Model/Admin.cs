using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project.Model
{
    internal class Admin:User
    {        
        private int adminID;
        private string adminType;
        private DateTime createdDate;

        public int AdminID
        {
            get { return adminID; }
            set { adminID = value; }
        }

        public string AdminType
        {
            get { return adminType; } 
            set { adminType = value; }
        }

        public DateTime CreatedDate
        {
            get { return createdDate; }
            set { createdDate = value; }
        }

        public Admin () { }

        public Admin(string type, string name, string gender, string password,
            string passwordResetCode,DateTime dateOfBirth, string bloodGroup, 
            string email, string adminType, DateTime createdDate)
            :base(type, name, gender, password, passwordResetCode, dateOfBirth,
                 bloodGroup, email)
        {
            this.adminType = adminType;
            this.createdDate = createdDate;
        }

    }
}
