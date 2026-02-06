using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CementStoreManagementSystem.Models;

namespace CementStoreManagementSystem.Repository
{
    public interface ICustomerRepository
    {
        IEnumerable<Customer> GetCustomerList();
        Customer GetCustomerListById(int id);
        int InsertCustomer(Customer customer);
        int UpdateCustomer(Customer customer);
        int DeleteCustomer(int id);
    }
}
