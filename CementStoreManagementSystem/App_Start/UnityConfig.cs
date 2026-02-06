using CementStoreManagementSystem.Repository;
using System.Web.Mvc;
using Unity;
using Unity.Mvc5;

namespace CementStoreManagementSystem
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
			var container = new UnityContainer();
            
            // register all your components with the container here
            // it is NOT necessary to register your controllers
            
            // e.g. container.RegisterType<ITestService, TestService>();
            container.RegisterType<IProductRepository, ProductRepository>();
            container.RegisterType<ICustomerRepository, CustomerRepository>();
            container.RegisterType<ICustomerOrderRepository, CustomerOrderRepository>();
            container.RegisterType<ISupplierRepository, SupplierRepository>();
            container.RegisterType<IOrderDetailsRepository, OrderDetailsRepository>();
            
            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }
    }
}