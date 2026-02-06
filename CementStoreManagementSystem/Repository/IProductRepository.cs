using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CementStoreManagementSystem.Models;

namespace CementStoreManagementSystem.Repository
{
   public interface IProductRepository
    {
        IEnumerable<Product> GetProductList();
        Product GetProductById(int id);
        int InsertProduct(Product product);
        int UpdateProduct(Product product);
        int DeleteProduct(int id);

    }
}
