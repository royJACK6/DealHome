using DealHome.BLL.Interfaces;
using DealHome.BLL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DealHome.PL.MVC.Controllers
{
    [Authorize]
    public class SaleController : Controller
    {
        private readonly ISaleService _saleService;
        private readonly IProductService _productService;
        private readonly IUserService _userService;

        public SaleController(ISaleService saleService, IProductService productService, IUserService userService)
        {
            _saleService = saleService;
            _productService = productService;
            _userService = userService;
        }

        public IActionResult Checkout(int productId)
        {
            SetUserBillInViewBag(); 
            var product = _productService.GetById(productId);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Product = product;
            return View(new SaleModel { ProductId = product.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(SaleModel model)
        {
            SetUserBillInViewBag();
            var product = _productService.GetById(model.ProductId);
            if (product == null)
            {
                return NotFound();
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                ModelState.AddModelError(string.Empty, "Utente non autenticato.");
                ViewBag.Product = product;
                return View(model);
            }

            var user = _userService.GetById(int.Parse(userId));
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Utente non trovato.");
                ViewBag.Product = product;
                return View(model);
            }

            model.UserId = user.Id;
            model.Date = DateTime.UtcNow;

            try
            {
                _saleService.Buy(model);

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Acquisto completato con successo!" });
                }

                return RedirectToAction("Details", "Product", new { id = model.ProductId });
            }
            catch (ArgumentException ex)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    string message = ex.Message;
                    if (message.Contains("You do not have enough funds"))
                        message = "Fondi insufficienti!";
                    else if (message.Contains("Product is not available"))
                        message = "Prodotto non disponibile!";

                    return Json(new { success = false, message = message });
                }

                ViewBag.Product = product;
                ViewBag.ErrorMessage = ex.Message;
                return View(model);
            }
        }

        private void SetUserBillInViewBag()
        {
            if (User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userId))
                {
                    var user = _userService.GetById(int.Parse(userId));
                    ViewBag.UserBill = user?.Bill.ToString("0.00");
                }
            }
        }
    }
}