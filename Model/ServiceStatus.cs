using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project.Model
{
    internal class ServiceStatus
    {
        private int appointmentID;
        private string status;
        private DateTime schaduleDate;
        private string paymentDetails;

        public int AppointmentID
        {  get { return appointmentID; } set { appointmentID = value; } }

        public string Status
            { get { return status; } set { status = value; } }

        public DateTime SchaduleDate
        { get { return schaduleDate; } set { schaduleDate = value; } }

        public string PaymentDetails
        {
            get { return paymentDetails; } set { paymentDetails = value; }
        }

            public ServiceStatus() { }
            public ServiceStatus(int appointmentID, string status, DateTime schaduleDate, string paymentDetails)
        {
            this.appointmentID = appointmentID;
            this.status = status;
            this.schaduleDate = schaduleDate;
            this.paymentDetails = paymentDetails;
            PaymentDetails = paymentDetails;
        }
    }
}
