using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Final_Project.Model;

namespace Final_Project.Controller
{
    internal class CustomerController
    {
        public void AddCustomer(int userID, string phoneNumber)
        {
            Customers customers = new Customers();
            customers.AddCustomer(userID, phoneNumber);
        }

        public Customer GetCustomerByCustomerID(int customerID)
        {
            Customers customer = new Customers();
            return customer.GetCustomerByCustomerID(customerID);
        }

        public Customer GetCustomerByUserID(int userID)
        {
            Customers customers = new Customers();
            return customers.GetCustomerByUserID(userID);
        }

        public void RemoveCustomer(int userID)
        {
            Customers customers = new Customers();
            customers.RemoveCustomer(userID);
        }

        public void UpdateCustomer(Customer customer)
        {
            Customers customers = new Customers();
            customers.UpdateCustomer(customer);
        }

        public int SearchCustomer(int userID)
        {
            Customers customers = new Customers();
            return customers.SearchCustomer(userID);
        }

        public List<Customer> GetAllCustomer()
        {
            Customers customers = new Customers();
            return customers.GetAllCustomer();
        }

    }
}
