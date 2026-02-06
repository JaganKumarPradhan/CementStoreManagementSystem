using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CementStoreManagementSystem.Models;
using System.Data.Entity;
using NLog;
using CementStoreManagementSystem.Repository;

namespace CementStoreManagementSystem.Controllers
{
    public class OrderDetailsController : Controller
    {
        private readonly IOrderDetailsRepository _orderDetailsRepository;
        private readonly Logger _logger = LogManager.GetCurrentClassLogger();

        public OrderDetailsController(IOrderDetailsRepository orderDetailsRepository)
        {
            _orderDetailsRepository = orderDetailsRepository;
        }
        // GET: OrderDetails
        public ActionResult GetOrderDetailsList()
        {
            List<OrderDetail> orderDetailsList = new List<OrderDetail>();

            try
            {
                _logger.Info("GetOrderDetailsList() method called.");
                orderDetailsList = _orderDetailsRepository.GetOrderDetailsList().ToList();
            }
            catch (Exception ex)
            {
                _logger.Error("Error occurred in GetOrderDetailsList(): " + ex.Message, ex);
            }
            finally
            {
                _logger.Info("GetOrderDetailsList() method execution completed.");
            }

            return View(orderDetailsList);
        }
        public ActionResult GetOrderDetailsListById(int id)
        {
            var orderDetails = _orderDetailsRepository.GetOrderDetailsListById(id);
            if (orderDetails == null)
                return HttpNotFound();
            return View(orderDetails);
        }
        [HttpGet]
        public ActionResult InsertOrderDetails()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult InsertOrderDetails(OrderDetail orderDetail)
        {
            try
            {
                _logger.Info("InsertOrderDetails() [POST] method called.");
                if (ModelState.IsValid)
                {
                    _orderDetailsRepository.InsertOrderDetails(orderDetail);
                    _logger.Info("Order details inserted successfully.");

                    return RedirectToAction("GetOrderDetailsList");
                }
                else
                {
                    _logger.Warn("InsertOrderDetails() [POST] - ModelState is invalid.");
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Error occurred in InsertOrderDetails() [POST]: " + ex.Message, ex);

            }
            finally
            {
                _logger.Info("InsertOrderDetails() [POST] method execution completed.");
            }
            return View(orderDetail);
        }
        [HttpGet]
        public ActionResult UpdateOrderDetails(int id)
        {
            OrderDetail orderDetail = null;
            try
            {
                _logger.Info("UpdateOrderDetails() [GET] method called with ID: " + id);

                orderDetail = _orderDetailsRepository.GetOrderDetailsListById(id);
                if (orderDetail == null)
                {
                    _logger.Warn("No OrderDetail found for ID: " + id);
                }
                else
                {
                    _logger.Info("OrderDetail retrieved successfully for ID: " + id);
                }
            }
            catch(Exception ex)
            {
                _logger.Error("Error occurred in UpdateOrderDetails() [GET]: " + ex.Message, ex);
            }
            finally
            {
                _logger.Info("UpdateOrderDetails() [GET] method execution completed.");
            }
            return View(orderDetail);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult UpdateOrderDetails(OrderDetail orderDetail)
        {
            try
            {
                _logger.Info("UpdateOrderDetails() [POST] method called.");

                if (ModelState.IsValid)
                {
                    _orderDetailsRepository.UpdateOrderDetails(orderDetail);
                    _logger.Info("Order detail updated successfully for ID: " + orderDetail.OrderDetailID);

                    return RedirectToAction("GetOrderDetailsList");
                }
                else
                {
                    _logger.Warn("UpdateOrderDetails() [POST] - ModelState is invalid.");
                }
            }
            catch(Exception ex)
            {
                _logger.Error("Error occurred in UpdateOrderDetails() [POST]: " + ex.Message, ex);
            }
            finally
            {
                _logger.Info("UpdateOrderDetails() [POST] method execution completed.");
            }
            return View(orderDetail);
        }
        [HttpGet]
        public ActionResult DeleteOrderDetails(int id)
        {
            OrderDetail orderDetail = null;
            try
            {
                _logger.Info("DeleteOrderDetails() [GET] method called with ID: " + id);

                orderDetail = _orderDetailsRepository.GetOrderDetailsListById(id);
                
                if (orderDetail == null)
                {
                    _logger.Warn("No OrderDetail found for ID: " + id);
                }
                else
                {
                    _logger.Info("OrderDetail retrieved successfully for deletion. ID: " + id);
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Error occurred in DeleteOrderDetails() [GET]: " + ex.Message, ex);
            }
            finally
            {
                _logger.Info("DeleteOrderDetails() [GET] method execution completed.");
            }

            return View(orderDetail);

        }
        [HttpPost, ActionName("DeleteOrderDetails")]
        [ValidateAntiForgeryToken]

        public ActionResult ConfirmDeleteOrderDetails(int id)
        {
            try
            {
                _logger.Info("ConfirmDeleteOrderDetails() [POST] method called with ID: " + id);

                var orderDetail = _orderDetailsRepository.GetOrderDetailsListById(id);
               
                if (orderDetail != null)
                {
                    _orderDetailsRepository.DeleteOrderDetails(orderDetail.OrderDetailID);
                    _logger.Info("OrderDetail deleted successfully. ID: " + orderDetail.OrderDetailID);

                    return RedirectToAction("GetOrderDetailsList");
                }
                else
                {
                    _logger.Warn("ConfirmDeleteOrderDetails() [POST] - No record found for ID: " + id);
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Error occurred in ConfirmDeleteOrderDetails() [POST]: " + ex.Message, ex);
            }
            finally
            {
                _logger.Info("ConfirmDeleteOrderDetails() [POST] method execution completed.");
            }

            return View();
        }
    }
}