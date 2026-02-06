using CementStoreManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace CementStoreManagementSystem.Repository
{
    public class OrderDetailsRepository : IOrderDetailsRepository
    {
        private readonly CementStoreDBEntities dc;
        public OrderDetailsRepository(CementStoreDBEntities cementStoreDBEntities)
        {
            dc = cementStoreDBEntities;
        }

        public IEnumerable<OrderDetail> GetOrderDetailsList()
        {
            return dc.OrderDetails.ToList();
        }

        public OrderDetail GetOrderDetailsListById(int id)
        {
            return dc.OrderDetails.Find(id);
        }

        public int InsertOrderDetails(OrderDetail orderDetail)
        {
           dc.OrderDetails  .Add(orderDetail);
            return dc.SaveChanges();
        }

        public int UpdateOrderDetails(OrderDetail orderDetail)
        {
            dc.Entry(orderDetail).State = EntityState.Modified;
            return dc.SaveChanges();
        }
        public int DeleteOrderDetails(int id)
        {
            var orderDetail = dc.OrderDetails.Find(id);
            if (orderDetail != null)
            {
                dc.OrderDetails.Remove(orderDetail);
                dc.SaveChanges();
            }
            return 0;
        }
    }
}