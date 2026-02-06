using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CementStoreManagementSystem.Models;

namespace CementStoreManagementSystem.Repository
{
    public interface ICustomerOrderRepository
    {
        IEnumerable<CustomerOrder> GetCustomerOrderList();
        CustomerOrder GetCustomerOrderById(int orderID);
        int InsertCustomerOrder(CustomerOrder customerOrder);
        int UpdateCustomerOrder(CustomerOrder customerOrder);
        int DeleteCustomerOrder(int id);
        IEnumerable<object> GetProductList();
    }
}
