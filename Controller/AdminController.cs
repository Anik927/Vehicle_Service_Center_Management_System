using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Final_Project.Model;

namespace Final_Project.Controller
{
    internal class AdminController
    {
        public void AddAdmin(Admin a)
        {
            Admins admins = new Admins();
            admins.AddAdmin(a);
        }

        public Admin GetAdminByUserID(int userID)
        {
            Admins admins = new Admins();
            return admins.GetAdminByUserID(userID);
        }

        public void RemoveAdmin(int userID)
        {
            Admins admins = new Admins();
            admins.RemoveAdmin(userID);
        }

        public void UpdateAdmin(Admin admin)
        {
            Admins admins = new Admins();
            admins.UpdateAdmin(admin);
        }

        public List<Admin> GetAllAdmin()
        {
            Admins admins = new Admins();
            return admins.GetAllAdmin();
        }

    }
}
