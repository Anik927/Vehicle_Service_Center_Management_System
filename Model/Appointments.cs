using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project.Model
{
    internal class Appointments
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        Appointment appointment = new Appointment();
        int appointmentID;
        DateTime scheduledDatel;
        string status;

        public void AddAppointment(Appointment appointment)
        {
            try
            {
                this.appointment = appointment;

                SqlCommand cmd = sda.GetQuery(
                                "INSERT INTO Appointment (CustomerID, MechanicID, ScheduledDate, Status, CreatedBy, TokenNumber,PaymentDetails) " +
                                "VALUES (@CustomerID, @MechanicID, @ScheduledDate, @Status, @CreatedBy, NEXT VALUE FOR TokenSequence, @PaymentDetails);");

                cmd.Parameters.AddWithValue("@CustomerID", appointment.CustomerID);
                cmd.Parameters.AddWithValue("@MechanicID", appointment.MechanicID);
                cmd.Parameters.AddWithValue("@ScheduledDate", appointment.ScheduledDate);
                cmd.Parameters.AddWithValue("@Status", appointment.Status);
                cmd.Parameters.AddWithValue("@CreatedBy", appointment.CreatedBy);
                cmd.Parameters.AddWithValue("@PaymentDetails", appointment.PaymentDetails);

                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
                cmd.Connection.Close();
            }

            catch (SqlException ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("General error: " + ex.Message);
                throw;
            }
        }

        public void RescheduleAppointment(int appointmentID, DateTime scheduledDate)
        {
            try
            {
                this.appointmentID = appointmentID;
                this.scheduledDatel = scheduledDate;
                
                SqlCommand cmd = sda.GetQuery("UPDATE [Appointment] SET " +
                                    "ScheduledDate = @scheduledDate WHERE AppointmentID = @appointmentID");

                cmd.Parameters.AddWithValue("@ScheduledDate", scheduledDate);
                cmd.Parameters.AddWithValue("@appointmentID", appointmentID);                

                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
                cmd.Connection.Close();
            }

            catch (SqlException ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("General error: " + ex.Message);
                throw;
            }
        }

        public void ChangeAppointmentStatus(string status, int appointmentID)
        {
            try
            {
                this.appointmentID = appointmentID;
                this.status = status;

                SqlCommand cmd = sda.GetQuery("UPDATE [Appointment] SET " +
                                    "Status = @status WHERE AppointmentID = @appointmentID");

                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@appointmentID", appointmentID);

                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
                cmd.Connection.Close();
            }

            catch (SqlException ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("General error: " + ex.Message);
                throw;
            }
        }

        public void RemoveAppointment(int appointmentID)
        {
            try
            {
                SqlCommand cmd = sda.GetQuery("DELETE FROM Appointment WHERE AppointmentID = @AppointmentID;");
                cmd.Parameters.AddWithValue("@AppointmentID", appointmentID);

                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
                cmd.Connection.Close();
            }

            catch (SqlException ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("General error: " + ex.Message);
                throw;
            }
        }

        public Appointment GetAppointmentByID(int appointmentID)
        {
            SqlCommand cmd = sda.GetQuery(@"SELECT AppointmentID,CustomerID, MechanicID, ScheduledDate, Status, 
                                            CreatedBy, TokenNumber, PaymentDetails from Appointment where AppointmentID = @AppointmentID");

            cmd.Parameters.AddWithValue("@AppointmentID", appointmentID);
            cmd.Connection.Open();

            SqlDataReader reader = cmd.ExecuteReader();
            Appointment a = null;

            if (reader.Read())
            {
                int customerID = reader.GetInt32(1);
                int mechanicID = reader.GetInt32(2);                
                DateTime scheduleDate = reader.GetDateTime(3);
                string status = reader.GetString(4);
                int createdBy = reader.GetInt32(5);
                int tokenNumber = reader.GetInt32(6);
                string paymentDetails = reader.GetString(7);


                a = new Appointment(customerID,mechanicID,scheduleDate,status,createdBy);              
            }

            reader.Close();
            cmd.Connection.Close();

            return a;
        }

        public List<Appointment> GetAllAppointment()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Appointment;");
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Appointment> appointmentList = new List<Appointment>();

            using (reader)
            {
                while (reader.Read())
                {
                    Appointment p = new Appointment();
                    p.AppointmentID = reader.GetInt32(0);            
                    p.CustomerID = reader.GetInt32(1);               
                    p.MechanicID = reader.GetInt32(2);               
                    p.ScheduledDate = reader.GetDateTime(3);         
                    p.Status = reader.GetString(4);                  
                    p.CreatedBy = reader.GetInt32(5);                
                    p.TokenNumber = reader.GetInt32(6);

                    appointmentList.Add(p);
                }

                reader.Close();
            }

            cmd.Connection.Close();

            return appointmentList;

        }

    }
}
