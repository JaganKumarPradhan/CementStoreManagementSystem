using CementStoreManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using NLog;
using CementStoreManagementSystem.Repository;
using CementStoreManagementSystem.ViewModel;

namespace CementStoreManagementSystem.Controllers
{
    public class CustomerOrderController : Controller
    {
        private readonly Logger logger = LogManager.GetCurrentClassLogger();
        private readonly ICustomerOrderRepository _repository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IProductRepository _productRepository;
        private readonly IOrderDetailsRepository _orderDetailsRepository;
        public CustomerOrderController(ICustomerOrderRepository customerOrderRepository, ICustomerRepository customerRepository,IProductRepository productRepository ,IOrderDetailsRepository  orderDetailsRepository)
        {
            _repository = customerOrderRepository;
            _customerRepository = customerRepository;
            _productRepository = productRepository;
            _orderDetailsRepository = orderDetailsRepository;
        }

        // GET: CustoemerOrder
        public ActionResult GetCustomerOrderList()
        {
            List<CustomerOrder> customerOrderList = new List<CustomerOrder>();
            try
            {
                logger.Info("GetCustomerOrderList() method is called");
                customerOrderList = _repository.GetCustomerOrderList().ToList();
            }
            catch (Exception ex)
            {
                logger.Error("Error occured in GetCustomerOrderList()", ex);
            }
            finally
            {
                logger.Info("GetCustomerOrderList() method is executed successfully");
            }
            return View(customerOrderList);
        }

        public ActionResult GetCustomerOrderById(int orderID)
        {
            var orderCustomer = _repository.GetCustomerOrderById(orderID);
            return View(orderCustomer);
        }

        [HttpGet]
        public ActionResult InsertCustomerOrder()
        {

            //try
            //{
            //    logger.Info("InsertCustomerOrder() [GET] method is called.");

            //    // Load dropdowns
            //    var customerOrder = _customerRepository.GetCustomerList();
            //    var products = 
            //    ViewBag.CustomerOrder = new SelectList(customerOrder, "CustomerID", "CustomerName");

            //    var products = _repository.GetCustomerOrderList().ToList();
            //    ViewBag.ProductList = new SelectList(products, "ProductID", "ProductName");

            //    logger.Info("Customer and product lists loaded successfully.");
            //    return View(products);
            //}
            //catch (Exception ex)
            //{
            //    logger.Error("Error occurred in InsertCustomerOrder() [GET] method.", ex);
            //    return View("Error");
            //}
            //finally
            //{
            //    logger.Info("InsertCustomerOrder() [GET] method execution completed.");
            //}
            //// Product dropdown
            ///
            try
            {
                logger.Info("[GET] InsertCustomerOrder called");

                var customers = _customerRepository.GetCustomerList();
                var products = _productRepository.GetProductList();

                var vm = new CustomerOrderViewModel
                {
                    CustomerList = customers.Select(c => new SelectListItem
                    {
                        Value = c.CustomerID.ToString(),
                        Text = c.CustomerName
                    }),
                    Products = products.Select(p => new ProductSelectItem
                    {
                        ProductID = p.ProductID,
                        ProductName = p.ProductName,
                        PricePerBag = p.PricePerBag,
                        Quantity = 0
                    }).ToList()
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                logger.Error(ex, "[GET] Error in InsertCustomerOrder");
                return View("Error");
            }
            finally
            {
                logger.Info("[GET] InsertCustomerOrder executed");
            }
        }
   
        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult InsertCustomerOrder(CustomerOrderViewModel vm)
        {
            try
            {
                logger.Info("[POST] InsertCustomerOrder called");
                if (ModelState.IsValid)
                {
                    // Filter selected products
                    var selectedProducts = vm.Products.Where(p => p.Quantity > 0).ToList();
                    
                    if (!selectedProducts.Any())
                    {
                        return View(vm);
                    }
                    // Insert CustomerOrder (header)
                    CustomerOrder order = new CustomerOrder
                    {
                        CustomerID = vm.CustomerID,
                        OrderDate = DateTime.Now,
                        TotalAmount = selectedProducts.Sum(p => p.Total)
                    };
                    _repository.InsertCustomerOrder(order);  // Insert the order header

                    // Insert OrderDetails
                    foreach (var p in selectedProducts)
                    {
                        OrderDetail detail = new OrderDetail
                        {
                            OrderID = order.OrderID,
                            ProductID = p.ProductID,
                            Quantity = p.Quantity,
                            Price = p.PricePerBag,
                            Total = p.Total
                        };

                        _orderDetailsRepository.InsertOrderDetails(detail); // ✅ Correct repository for details

                        // Update stock
                        var product = _productRepository.GetProductById(p.ProductID);
                        product.Quantity -= p.Quantity;
                        _productRepository.UpdateProduct(product);
                    }


                    logger.Info($"[POST] CustomerOrder saved successfully. ID={order.OrderID}");
                    return RedirectToAction("GetCustomerOrderList");
                }

                logger.Warn("[POST] Model validation failed");
                return View(vm);
            }
            catch (Exception ex)
            {
                logger.Error(ex, "[POST] Error in InsertCustomerOrder");
                return View("Error");
            }
        }



        //decimal totalAmount = 0;

        //foreach (var item in dc.Products)
        //{
        //    var product = dc.Products.Find(item.ProductID);
        //    if (product != null && product.Quantity >= item.Quantity)
        //    {
        //        OrderDetail order = new OrderDetail
        //        {
        //            OrderID = customerOrder.OrderID,
        //            ProductID = item.ProductID,
        //            Quantity = product.Quantity,
        //            Price = product.PricePerBag,
        //            Total = item.Quantity * product.PricePerBag,
        //        };
        //        dc.OrderDetails.Add(order);

        //        product.Quantity -= item.Quantity;
        //        totalAmount += order.Total;
        //    }
        //    else
        //    {
        //        ViewBag.Error = $"Not enough stock for {product.ProductName}";
        //        return View();
        //    }
        //    customerOrder.TotalAmount = totalAmount;

        //    return RedirectToAction("GetCustomerOrderList");

        //}
 

        [HttpGet]
        public ActionResult UpdateCustomerOrder(int id)
        {
            CustomerOrder customerOrder = null;
            try
            {
                logger.Info("UpdateCustomerOrder() [GET] method is called with OrderID = " + id);
                customerOrder = _repository.GetCustomerOrderById(id);

                if (customerOrder == null)
                {
                    logger.Warn($"No CustomerOrder found with OrderID = {id}");
                    return HttpNotFound();
                }

                logger.Info($"CustomerOrder with OrderID = {id} loaded successfully.");
                return View(customerOrder);

            }
            catch (Exception ex)
            {
                logger.Error("Error occurred in UpdateCustomerOrder() [GET] method.", ex);
                return View("Error");
            }
            finally
            {
                logger.Info("UpdateCustomerOrder() [GET] method execution completed.");
            }

        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult UpdateCustomerOrder(CustomerOrder customerOrder)
        {
            try
            {
                logger.Info("UpdateCustomerOrder() [POST] method is called.");

                if (ModelState.IsValid)
                {
                    _repository.UpdateCustomerOrder(customerOrder);
                    logger.Info($"CustomerOrder with OrderID = {customerOrder.OrderID} updated successfully.");
                    return RedirectToAction("GetCustomerOrderList");
                }
                else
                {
                    logger.Warn("ModelState is invalid in UpdateCustomerOrder() [POST].");
                }
            }

            catch (Exception ex)
            {
                logger.Error("Error occurred in UpdateCustomerOrder() [POST] method.", ex);
                return View("Error");
            }
            finally
            {
                logger.Info("UpdateCustomerOrder() [POST] method execution completed.");

            }

            return View(customerOrder);
        }
        [HttpGet]
        public ActionResult DeleteCustomerOrder(int id)
        {
            var order = _repository.GetCustomerOrderById(id);
            return View(order);
        }

        [HttpPost, ActionName("DeleteCustomerOrder")]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmDeleteCustomerOrder(int id)
        {
            CustomerOrder order = null;
            try
            {
                logger.Info("ConfirmDeleteCustomerOrder() [POST] method is called with OrderID = " + id);

                order = _repository.GetCustomerOrderById(id);


                if (order == null)
                {
                    logger.Warn($"CustomerOrder with OrderID = {id} not found during delete operation.");
                    return HttpNotFound();
                }

                _repository.DeleteCustomerOrder(id);


                logger.Info($"CustomerOrder with OrderID = {id} deleted successfully.");
                return RedirectToAction("GetCustomerOrderList");
            }
            catch (Exception ex)
            {
                logger.Error("Error occurred in ConfirmDeleteCustomerOrder() [POST] method.", ex);
                return View("Error");
            }
            finally
            {
                logger.Info("ConfirmDeleteCustomerOrder() [POST] method execution completed.");
            }
            

        }
    }
}