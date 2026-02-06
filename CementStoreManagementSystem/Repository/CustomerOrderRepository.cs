using CementStoreManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace CementStoreManagementSystem.Repository
{
    public class CustomerOrderRepository : ICustomerOrderRepository
    {
        private readonly CementStoreDBEntities dc;
        public CustomerOrderRepository(CementStoreDBEntities cementStoreDBEntities)
        {
            dc = cementStoreDBEntities;
        }
        public IEnumerable<CustomerOrder> GetCustomerOrderList()
        {
           return dc.CustomerOrders.ToList();
        }
        public CustomerOrder GetCustomerOrderById(int orderID)
        {
            return dc.CustomerOrders.Find(orderID);
        }       

        public int InsertCustomerOrder(CustomerOrder customerOrder)
        {
            dc.CustomerOrders.Add(customerOrder);
            return dc.SaveChanges();
        }

        public int UpdateCustomerOrder(CustomerOrder customerOrder)
        {
            dc.Entry(customerOrder).State = EntityState.Modified;
            return dc.SaveChanges();
        }
        public int DeleteCustomerOrder(int id)
        {
            var customerOrder = dc.CustomerOrders.Find(id);
            if (customerOrder != null)
            {
                dc.CustomerOrders.Remove(customerOrder);
                dc.SaveChanges();
            }
            return 0;
        }

        public IEnumerable<object> GetProductList()
        {
            throw new NotImplementedException();
        }
    }
}