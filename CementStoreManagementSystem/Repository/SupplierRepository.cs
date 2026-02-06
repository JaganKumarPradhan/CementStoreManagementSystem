using CementStoreManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace CementStoreManagementSystem.Repository
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly CementStoreDBEntities dc;
        public SupplierRepository()
        {
           dc = new CementStoreDBEntities();
        }

        public IEnumerable<Supplier> GetSupplierList()
        {
           return dc.Suppliers.ToList();
        }

        public Supplier GetSupplierListById(int id)
        {
            return dc.Suppliers.Find(id);
        }

        public int InsertSupplier(Supplier supplier)
        {
           dc.Suppliers.Add(supplier);
            return dc.SaveChanges();
        }

        public int UpdateSupplier(Supplier supplier)
        {
            dc.Entry(supplier).State = EntityState.Modified;
            return dc.SaveChanges();
        }
        public int DeleteSupplier(int id)
        {
            var supplier = dc.Suppliers.Find(id);
            if(supplier != null)
            {
                dc.Suppliers.Remove(supplier);
                return dc.SaveChanges();
            }
            return 0;
        }
    }
}