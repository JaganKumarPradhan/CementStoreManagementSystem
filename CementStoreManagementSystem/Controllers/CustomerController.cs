using CementStoreManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using NLog;
using CementStoreManagementSystem.Repository;

namespace CementStoreManagementSystem.Controllers
{
    public class CustomerController : Controller
    {
        private readonly Logger logger = LogManager.GetCurrentClassLogger();
        private readonly ICustomerRepository _customerRepository;

        public CustomerController(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        // GET: 
        public ActionResult GetCustomerList()
        {
            List<Customer> customer = new List<Customer>();
            try
            {
                logger.Info("GetCustomerList() method is called");
                customer = _customerRepository.GetCustomerList().ToList();
            }
            catch (Exception ex)
            {
                logger.Error("Error occured in GetCustomerList()", ex);
            }
            finally
            {
                logger.Info("GetCustomerList() method is executed successfully");
            }
            return View(customer);
        }
        public ActionResult GetCustomerListById(int id)
        {
            var customer = _customerRepository.GetCustomerListById(id);
            return View(customer);
        }
        [HttpGet]
        public ActionResult InsertCustomer()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InsertCustomer(Customer customer)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    logger.Info("InsertCustomer() [POST] method is called");
                    _customerRepository.InsertCustomer(customer);

                    logger.Info($"InsertCustomer() [POST]  inserted successfully.");
                    return RedirectToAction("GetCustomerList");
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error occured in InsertCustomer() [POST]", ex);
            }
            finally
            {
                logger.Info("InsertCustomer() [POST] method is executed successfully");

            }
            return View(customer);

        }
        [HttpGet]
        public ActionResult UpdateCustomer(int id)
        {
            Customer customer = null;
            try
            {
                logger.Info("UpdateCustomer()  [GET] method is called");
                customer = _customerRepository.GetCustomerListById(id);
            }
            catch (Exception ex)
            {
                logger.Error("Error occured in UpdateCustomer()  [GET]", ex);

            }
            finally
            {
                logger.Info("UpdateCustomer()  [GET] method is executed successfully");
            }
            return View(customer);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult UpdateCustomer(Customer customer)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    logger.Info("UpdateCustomer() [POST] method is called");
                    _customerRepository.UpdateCustomer(customer);
                    return RedirectToAction("GetCustomerList");
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error occured in UpdateCustomer() [POST]", ex);
            }
            finally
            {
                logger.Info("UpdateCustomer() [POST] method is executed successfully");
            }

            return View(customer);
        }
        [HttpGet]
        public ActionResult DeleteCustomer(int id)
        {
            Customer customer = null;
            try
            {
                logger.Info("DeleteCustomer()  [GET] method is called");
                customer = _customerRepository.GetCustomerListById(id);
            }
            catch (Exception ex)
            {
                logger.Error("Error occured in DeleteCustomer()  [GET]", ex);
            }
            finally
            {
                logger.Info("DeleteCustomer()  [GET] method is executed successfully");
            }
            return View(customer);
        }
        [HttpPost, ActionName("DeleteCustomer")]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmDeleteCustomer(int id)
        {
            Customer customer = null;
            try
            {
                logger.Info("DeleteCustomer()  [POST] method is called");
                customer = _customerRepository.GetCustomerListById(id);

                if (customer != null)
                    _customerRepository.DeleteCustomer(customer.CustomerID);

                return RedirectToAction("GetCustomerList");

            }
            catch (Exception ex)
            {
                logger.Error("Error occured in DeleteCustomer()  [POST]", ex);
            }
            finally
            {
                logger.Info("DeleteCustomer()  [POST] method is executed successfully");

            }

            return View(customer);
        }

    }
}