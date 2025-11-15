using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Final_Project.Model
{
    internal class ServiceStatusS
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();
        public List<ServiceStatus> GetAllServiceStatus(int customerID)
        {
            SqlCommand cmd = sda.GetQuery("SELECT AppointmentID, Status, ScheduledDate, PaymentDetails FROM Appointment WHERE CustomerID = @CustomerID;");
            cmd.Parameters.AddWithValue("@CustomerID", customerID);
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<ServiceStatus> serviceStatusList = new List<ServiceStatus>();

            using (reader)
            {
                while (reader.Read())
                {
                    ServiceStatus p = new ServiceStatus();
                    p.AppointmentID = reader.GetInt32(0);
                    p.Status = reader.GetString(1);
                    p.SchaduleDate = reader.GetDateTime(2);
                    p.PaymentDetails = reader.IsDBNull(3) ? "N/A" : reader.GetString(3);

                    serviceStatusList.Add(p);
                }

                reader.Close();
            }

            cmd.Connection.Close();

            return serviceStatusList;

        }
    }
}
