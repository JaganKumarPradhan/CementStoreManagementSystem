using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using CementStoreManagementSystem.Models;
using NLog;
using CementStoreManagementSystem.Repository;

namespace CementStoreManagementSystem.Controllers
{
    public class SupplierController : Controller
    {
        private readonly Logger logger = LogManager.GetCurrentClassLogger();
        private readonly ISupplierRepository _supplierRepository;
        public SupplierController(ISupplierRepository supplierRepository)
        {
         _supplierRepository = supplierRepository;  
        }
        // GET: Supplier
        public ActionResult GetSupplierList()
        {
            List<Supplier> suppliers = new List<Supplier>();
            try
            {
                logger.Info("GetSupplierList() method is called.");
                suppliers = _supplierRepository.GetSupplierList().ToList();
                logger.Info($"Total {suppliers.Count} suppliers retrieved successfully.");

            }
            catch (Exception ex)
            {
                logger.Error("Error occurred in GetSupplierList() method.", ex);
                return View("Error");
            }
            finally
            {
                logger.Info("GetSupplierList() method execution completed.");
            }
            return View(suppliers);
        }
        public ActionResult GetSupplierListById(int id)
        {
            var supplier = _supplierRepository.GetSupplierListById(id);
            return View(supplier);
        }
        [HttpGet]
        public ActionResult InsertSupplier()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InsertSupplier(Supplier supplier)
        {
            try
            {
                logger.Info("InsertSupplier() [POST] method is called.");

                if (ModelState.IsValid)
                {
                    _supplierRepository.InsertSupplier(supplier);

                    logger.Info($"New supplier '{supplier.SupplierName}' added successfully with ID = {supplier.SupplierID}.");
                    return RedirectToAction("GetSupplierList");
                }
                else
                {
                    logger.Warn("ModelState is invalid in InsertSupplier() [POST].");
                }

            }
            catch (Exception ex)
            {
                logger.Error("Error occurred in InsertSupplier() [POST] method.", ex);
                return View("Error");
            }
            finally
            {
                logger.Info("InsertSupplier() [POST] method execution completed.");
            }
            return View(supplier);
        }
        [HttpGet]
        public ActionResult UpdateSupplier(int id)
        {
            Supplier supplier = null;
            try
            {
                logger.Info("UpdateSupplier() [GET] method is called with SupplierID = " + id);
                supplier = _supplierRepository.GetSupplierListById(id);

                if (supplier == null)
                {
                    logger.Warn($"No supplier found with SupplierID = {id}");
                    return HttpNotFound();
                }
                logger.Info($"Supplier with SupplierID = {id} loaded successfully for editing.");
            }
            catch (Exception ex)
            {
                logger.Error("Error occurred in UpdateSupplier() [GET] method.", ex);
                return View("Error");
            }
            finally
            {
                logger.Info("UpdateSupplier() [GET] method execution completed.");
            }

            return View(supplier);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateSupplier(Supplier supplier)
        {
            try
            {
                logger.Info("UpdateSupplier() [POST] method called");

                if (ModelState.IsValid)
                {
                    logger.Info("ModelState is valid for SupplierID: " + supplier.SupplierID);
                    var existing = _supplierRepository.GetSupplierList().Where(x => x.SupplierID == supplier.SupplierID).FirstOrDefault();

                    if (existing != null)
                    {
                        logger.Info("Supplier found with ID: " + supplier.SupplierID);

                        existing.SupplierName = supplier.SupplierName;
                        existing.Mobile = supplier.Mobile;
                        existing.Address = supplier.Address;
                       
                        _supplierRepository.UpdateSupplier(existing);

                        logger.Info("Supplier updated successfully for ID: " + supplier.SupplierID);
                        return RedirectToAction("GetSupplierList");
                    }
                    else
                    {
                        logger.Warn("No supplier found with ID: " + supplier.SupplierID);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error occurred in UpdateSupplier() [POST] for SupplierID: " + supplier.SupplierID);
            }
            finally
            {
                logger.Info("UpdateSupplier() [POST] method execution completed");
            }

            return View(supplier);
        }
        [HttpGet]
        public ActionResult DeleteSupplier(int id)
        {
            Supplier supplier = null;
            try
            {
                logger.Info("DeleteSupplier() [GET] method called with ID: " + id);
                supplier = _supplierRepository.GetSupplierListById(id);
                if (supplier != null)
                {
                    logger.Info("Supplier found with ID: " + id);
                }
                else
                {
                    logger.Warn("No supplier found with ID: " + id);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error occurred in DeleteSupplier() [GET] for ID: " + id);
            }
            finally
            {
                logger.Info("DeleteSupplier() [GET] method execution completed");
            }

            return View(supplier);
        }
        [HttpPost, ActionName("DeleteSupplier")]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmDeleteSupplier(int id)
        {
            try
            {
                logger.Info("ConfirmDeleteSupplier() [POST] called with ID: " + id);

                var suppier = _supplierRepository.GetSupplierListById(id);
                if (suppier != null)
                {
                    _supplierRepository.DeleteSupplier(suppier.SupplierID);
                    logger.Info("Supplier deleted successfully with ID: " + id);
                    return RedirectToAction("GetSupplierList");
                }
                else
                {
                    logger.Warn("Attempted to delete supplier, but not found with ID: " + id);
                }

            }
            catch (Exception ex)
            {
                logger.Error(ex, "Error occurred in ConfirmDeleteSupplier() [POST] for ID: " + id);
            }
            finally
            {
                logger.Info("ConfirmDeleteSupplier() [POST] method execution completed");
            }

            return View();
        }
    }
}