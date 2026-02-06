using CementStoreManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace CementStoreManagementSystem.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly CementStoreDBEntities dc;

        public ProductRepository(CementStoreDBEntities cementStoreDBEntities)
        {
            dc = cementStoreDBEntities;
        }   

        public IEnumerable<Product> GetProductList()
        {
            return dc.Products.ToList();
        }
        public Product GetProductById(int id)
        {
            return dc.Products.Find(id); // EF fetches only one row
        }
        public int InsertProduct(Product product)
        {
            dc.Products.Add(product);
            return dc.SaveChanges();
        }

        public int UpdateProduct(Product product)
        {
            dc.Entry(product).State = EntityState.Modified;
            return dc.SaveChanges();
        }
        public int DeleteProduct(int id)
        {
           var product = dc.Products.Find(id);
            if (product != null)
            {
                // Remove it from DbSet
                dc.Products.Remove(product);               
                return dc.SaveChanges();
            }
            return 0;

        }
    }
}