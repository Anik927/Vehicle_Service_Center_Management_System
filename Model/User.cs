using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project
{
    public class User
    {
        protected int userID;
        protected string type;
        protected string name;
        protected string gender;
        protected string password;
        protected string passwordResetCode;
        protected DateTime dateOfBirth;
        protected string bloodGroup;
        protected string email;

        public int UserID
        {
            get { return userID; }
            set { userID = value; }
        }

        public string Type
        {
            get { return type; }
            set { type = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Gender
        {
            get { return gender; }
            set { gender = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public string PasswordResetCode
        {
            get { return passwordResetCode; }
            set { passwordResetCode = value; }
        }

        public DateTime DateOfBirth
        {
            get { return dateOfBirth; }
            set { dateOfBirth = value; }
        }

        public string BloodGroup
        {
            get { return bloodGroup; }
            set { bloodGroup = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public User() { }

        public User(string type, string name, string gender, string password, string passwordResetCode, DateTime dateOfBirth, string bloodGroup, string email)
        {
            this.type = type;
            this.name = name;
            this.gender = gender;
            this.password = password;
            this.passwordResetCode = passwordResetCode;
            this.dateOfBirth = dateOfBirth;
            this.bloodGroup = bloodGroup;
            this.email = email;
            
        }
    }
}
