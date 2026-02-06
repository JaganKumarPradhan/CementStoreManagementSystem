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
    public class ProductController : Controller
    {
        private readonly Logger logger = LogManager.GetCurrentClassLogger();
        private readonly IProductRepository _productRepository;
        private readonly ISupplierRepository _supplierRepository;

        public ProductController(IProductRepository product, ISupplierRepository supplierRepository)
        {

            _productRepository = product;
            _supplierRepository = supplierRepository;
        }
        // GET: Product
        public ActionResult GetProductList()
        {
            List<Product> products = new List<Product>();
            try
            {
                logger.Info("GetProductList() method is called");
                products = _productRepository.GetProductList().ToList();
            }
            catch (Exception ex)
            {
                logger.Error("Error occured in GetProductList()", ex);
            }
            finally
            {
                logger.Info("GetProductList() method is executed successfully");
            }
            return View(products);
        }
        public ActionResult GetProductById(int id)
        {
            var product = _productRepository.GetProductById(id);
            if (product == null)
                return HttpNotFound();

            return View(product); // Pass product to a View
        }
        [HttpGet]
        public ActionResult InsertProduct()
        {
            try
            {
                logger.Info("[GET] InsertProduct() method is called ");
                
                var supplierList = _supplierRepository.GetSupplierList();
                ViewBag.SupplierList = new SelectList(supplierList, "SupplierID", "SupplierName");

            }
            catch (Exception ex)
            {
                logger.Error("[GET] Error occured in InsertProduct()", ex);
            }
            finally
            {
                logger.Info("[GET] InsertProduct() method is executed successfully");
            }

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InsertProduct(Product product)
        {
            logger.Info("[POST] InsertProduct() method is called.");
            try
            {
                if (ModelState.IsValid)
                {
                    logger.Info($"[POST] Product inserted successfully: {product.ProductName}, ID = {product.ProductID}");

                    _productRepository.InsertProduct(product);

                    return RedirectToAction("GetProductList");
                }
                else
                {
                    logger.Warn("[POST] Model validation failed while inserting product.");
                    return View(product);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, "[POST] Error occurred while inserting product.");
            }
            finally
            {
                logger.Info("[POST] InsertProduct() method execution completed.");

            } 
            // Repopulate dropdown before returning the view
            var supplierList = _supplierRepository.GetSupplierList();
            ViewBag.SupplierList = new SelectList(supplierList, "SupplierID", "SupplierName", product.SupplierID);


            return View(product);
        }
        [HttpGet]
        public ActionResult UpdateProduct(int id)
        {
            Product product = null;
            try
            {
                product = _productRepository.GetProductById(id);
                if (product == null)
                {
                    logger.Warn($"[GET] No product found with ID = {id}");
                    return HttpNotFound();
                }
                logger.Info($"UpdateProduct() [GET] called for ProductID = {id}");
                var supplier = _supplierRepository.GetSupplierList();
                ViewBag.SupplierList = new SelectList(supplier, "SupplierID", "SupplierName", product.SupplierID);

                product = _productRepository.GetProductById(id);
                if (product == null)
                {
                    logger.Warn($"[GET] No product found with ID = {id}");
                    return HttpNotFound();
                }
                logger.Info($"[GET] Product retrieved successfully: {product.ProductName}");
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"[GET] Error occurred while fetching product with ID = {id}");
            }
            finally
            {
                logger.Info($"UpdateProduct() [GET] method execution completed for ProductID = {id}");
            }

            return View(product);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateProduct(Product product)
        {
            logger.Info($"UpdateProduct() [POST] called for ProductID = {product.ProductID}");
            try
            {
                if (ModelState.IsValid)
                {
                    _productRepository.UpdateProduct(product);

                    logger.Info($"[POST] Product updated successfully: {product.ProductName}, ID = {product.ProductID}");
                    return RedirectToAction("GetProductList");
                }
                else
                {
                    logger.Warn($"[POST] Model validation failed while updating ProductID = {product.ProductID}");
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"[POST] Error occurred while updating ProductID = {product.ProductID}");
            }
            finally
            {
                logger.Info($"UpdateProduct() [POST] method execution completed for ProductID = {product.ProductID}");
            }
            var suppliers = _supplierRepository.GetSupplierList().ToList();
            ViewBag.SupplierList = new SelectList(suppliers, "SupplierID", "SupplierName", product.SupplierID);

            return View(product);

        }

        [HttpGet]
        public ActionResult DeleteProduct(int id)
        {
            Product product = null;

            try
            {
                logger.Info($"DeleteProduct() [GET] called for ProductID = {id}");

                product = _productRepository.GetProductById(id);

                if (product == null)
                {
                    logger.Warn($"[GET] No product found with ID = {id}");
                    return HttpNotFound();
                }

                logger.Info($"[GET] Product loaded for deletion: {product.ProductName}");
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"[GET] Error occurred while fetching ProductID = {id} for deletion");
                return new HttpStatusCodeResult(500, "Error loading product for deletion");
            }
            finally
            {
                logger.Info($"DeleteProduct() [GET] execution completed for ProductID = {id}");
            }

            return View(product);
        }

        [HttpPost, ActionName("DeleteProduct")]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmDeleteProduct(int id)
        {
            logger.Info($"ConfirmDeleteProduct() [POST] called for ProductID = {id}");

            try
            {
                var product = _productRepository.GetProductById(id);

                if (product == null)
                {
                    logger.Warn($"[POST] No product found to delete with ID = {id}");
                    return HttpNotFound();
                }

                _productRepository.DeleteProduct(id);
                   

                logger.Info($"[POST] Product deleted successfully: {product.ProductName}, ID = {id}");
                return RedirectToAction("GetProductList");
            }
            catch (Exception ex)
            {
                logger.Error(ex, $"[POST] Error occurred while deleting ProductID = {id}");
                return new HttpStatusCodeResult(500, "Error deleting product");
            }
            finally
            {
                logger.Info($"ConfirmDeleteProduct() [POST] execution completed for ProductID = {id}");
            }
        }

    }
}