using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Final_Project.Model;

namespace Final_Project.Controller
{
    internal class UserController
    {
        public int AddUser(User user)
        {
            Users users = new Users();
            return users.AddUser(user);
        }

        public List<User> GetAllUser()
        {
            Users users = new Users();
            return users.GetAllUser();
        }


        public User SearchUser(int userId)
        {
            Users users = new Users();
            return users.SearchUser(userId);
        }

    }
}
