using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Final_Project.Model;

namespace Final_Project.Controller
{
    internal class AppointmentController
    {
        public void AddAppointment(Appointment appointment)
        {
            Appointments appointments = new Appointments();
            appointments.AddAppointment(appointment);
        }

        public void ChangeAppointmentStatus(string status, int appointmentID)
        {
            Appointments appointments = new Appointments();
            appointments.ChangeAppointmentStatus(status, appointmentID);
        }

        public void RescheduleAppointment(int appointmentID, DateTime scheduledDate)
        {
            Appointments appointments = new Appointments();
            appointments.RescheduleAppointment(appointmentID, scheduledDate);
        }

        public List<Appointment> GetAllAppointment()
        {
            Appointments appointments = new Appointments();
            return appointments.GetAllAppointment();
        }

        public Appointment GetAppointmentByID(int appointmentID)
        {
            Appointments appointments = new Appointments();
            return appointments.GetAppointmentByID(appointmentID);
        }

        public void RemoveAppointment(int appointmentID)
        {
            Appointments appointments = new Appointments();
            appointments.RemoveAppointment(appointmentID);
        }

    }
}
