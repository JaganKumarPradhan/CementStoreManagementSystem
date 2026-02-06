using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CementStoreManagementSystem.ViewModel
{
    public class CustomerOrderViewModel
    {
        public int? CustomerID { get; set; }
        public decimal? TotalAmount { get; set; }

        public List<ProductSelectItem> Products { get; set; } = new List<ProductSelectItem>();
        public IEnumerable<SelectListItem> CustomerList { get; set; }
    }

    public class ProductSelectItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal PricePerBag { get; set; }
        public int Quantity { get; set; }
        public decimal Total => Quantity * PricePerBag;
    }

}