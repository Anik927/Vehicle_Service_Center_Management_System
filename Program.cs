using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Final_Project.Model;
using Final_Project.View;
using System.Windows.Forms;

namespace Final_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.Write("Welcome To The Beginning Of The End");
            //Console.WriteLine("\n" + new string('-', 50));

            //User u1 = new User("Admin","Nafi","M","Pass","2231",DateTime.Now,"A+","mirzaanik927@gmail.com","High",DateTime.Now.AddDays(-3));
            //Admin a1 = new Admin("Admin","Nuha","F","Pass","2231",DateTime.Now,"A+","nuha@gmail.com","High",DateTime.Now.AddDays(-3));
            //Users users = new Users();
            //Admins admins = new Admins();
            //admins.AddAdmin(a1);
            //


            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());

            //User user = new User();
            //WelcomeForm wf = new WelcomeForm(user);
            //wf.ShowDialog();

            //Console.WriteLine(BCrypt.Net.BCrypt.HashPassword("pass"));

            // was trying to do login , have to add scearch user by id then rest of the work

        }
    }
}
