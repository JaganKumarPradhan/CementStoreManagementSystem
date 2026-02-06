using CementStoreManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CementStoreManagementSystem.Repository
{
    public interface ISupplierRepository
    {
        IEnumerable<Supplier> GetSupplierList();

        Supplier GetSupplierListById(int id);
        int InsertSupplier(Supplier supplier);
        int UpdateSupplier(Supplier supplier);
        int DeleteSupplier(int id);
    }
}
