using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CementStoreManagementSystem.Models;

namespace CementStoreManagementSystem.Repository
{
   public interface IOrderDetailsRepository
    {
        IEnumerable<OrderDetail> GetOrderDetailsList();
        OrderDetail GetOrderDetailsListById(int id);
        int InsertOrderDetails(OrderDetail orderDetail);
        int UpdateOrderDetails(OrderDetail orderDetail);
        int DeleteOrderDetails(int id);

    }
}
