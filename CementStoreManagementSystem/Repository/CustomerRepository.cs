using CementStoreManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace CementStoreManagementSystem.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly CementStoreDBEntities dc;
        public CustomerRepository(CementStoreDBEntities cementStoreDBEntities) 
        {
            dc = cementStoreDBEntities;
        }
        public IEnumerable<Customer> GetCustomerList()
        {
            return dc.Customers.ToList();
        }

        public Customer GetCustomerListById(int id)
        {
           return dc.Customers.Find(id);
            
        }

        public int InsertCustomer(Customer customer)
        {
            dc.Customers.Add(customer);
            return dc.SaveChanges();
        }

        public int UpdateCustomer(Customer customer)
        {
            dc.Entry(customer).State = EntityState.Modified;
            return dc.SaveChanges();
        }
        public int DeleteCustomer(int id)
        {
            var customer = dc.Customers.Find(id);
            if (customer != null)
            {
                dc.Customers.Remove(customer);
                return dc.SaveChanges();
            }
            return 0;

        }
    }
}