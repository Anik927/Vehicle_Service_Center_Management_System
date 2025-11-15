using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project.Model
{
    internal class Customer:User
    {
        private int customerID;
        private string phoneNumber;      
        private int tokenNumber;

        public int CustomerID
        {
            get { return customerID; }
            set { customerID = value; }
        }

       
        
        public string PhoneNumber
        {
            get { return phoneNumber; } 
            set { phoneNumber = value; } 
        }        

        public Customer() { }

        public Customer(string type, string name, string gender, string password,
            string passwordResetCode, DateTime dateOfBirth, string bloodGroup,
            string email, string phoneNumber)
            : base(type, name, gender, password, passwordResetCode, dateOfBirth,
                 bloodGroup, email)
        {
            //this.customerID = customerID;
            this.phoneNumber = phoneNumber;
            //this.tokenNumber = tokenNumber;
        }


    }
}
