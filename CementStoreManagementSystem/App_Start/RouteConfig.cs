using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace CementStoreManagementSystem
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");



            routes.MapRoute(
              name: "Product",
              url: "{controller}/{action}/{id}",
              defaults: new { controller = "Product", action = "GetProductList", id = UrlParameter.Optional }
          );

            routes.MapRoute(
                name: "CustomerOrder",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "CustomerOrder", action = "GetCustomerOrderList", id = UrlParameter.Optional }
            );


            routes.MapRoute(
                name: "Supplier",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Supplier", action = "GetSupplierList", id = UrlParameter.Optional }
            );

            routes.MapRoute(
               name: "Default",
               url: "{controller}/{action}/{id}",
               defaults: new { controller = "Customer", action = "GetCustomerList", id = UrlParameter.Optional }
           );
        }
    }
}
