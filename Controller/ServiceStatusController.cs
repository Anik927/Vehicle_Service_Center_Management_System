using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Final_Project.Model;

namespace Final_Project.Controller
{
    internal class ServiceStatusController
    {
        public List<ServiceStatus> GetAllServiceStatus(int aa)
        {
            ServiceStatusS a = new ServiceStatusS();
            return a.GetAllServiceStatus(aa);
        }
    }
}
