using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project.Model
{
    internal class Appointment
    {
        private int appointmentID;
        private int customerID;
        private int mechanicID;
        private int tokenNumber;
        private DateTime scheduledDate;
        private string status;
        private int createdBy;
        private string paymentDetails;



        public int AppointmentID
        {
            get { return appointmentID; }
            set { appointmentID = value; }
        }      

        public int TokenNumber
        {
            get { return tokenNumber; }
            set { tokenNumber = value; }
        }

        public int CustomerID
        {
            get { return customerID; }
            set { customerID = value; }
        }

        public int MechanicID
        {
            get { return mechanicID; }
            set { mechanicID = value; }
        }

        public DateTime ScheduledDate
        {
            get { return scheduledDate; }
            set { scheduledDate = value; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        public int CreatedBy
        {
            get { return createdBy; }
            set { createdBy = value; }
        }

        public string PaymentDetails
        {
            get { return paymentDetails; }
            set { paymentDetails = value; }
        }

        public Appointment() { }

        public Appointment( int customerID, int mechanicID, 
            DateTime scheduledDate, string status, int createdBy)
        {
            
            this.customerID = customerID;
            this.mechanicID = mechanicID;
            this.scheduledDate = scheduledDate;
            this.status = status;
            this.createdBy = createdBy;
        }



    }
}
