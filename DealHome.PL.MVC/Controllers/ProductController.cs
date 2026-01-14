using DealHome.BLL.Interfaces;
using DealHome.BLL.Models;
using DealHome.BLL.Services;
using DealHome.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace DealHome.PL.MVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IUserService _userService;
        private readonly IPictureService _pictureService;

        public ProductController(IProductService productService, ICategoryService categoryService, IUserService userService, IPictureService pictureService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _userService = userService;
            _pictureService = pictureService;
        }

        public IActionResult Index()
        {
            SetUserBillInViewBag(); 
            var products = _productService.GetAll();
            var categories = _categoryService.GetAll();
            ViewBag.CategoryTypeById = categories.ToDictionary(c => c.Id, c => c.Type);
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> GetProductImage(int id)
        {
            var picture = await _pictureService.GetPictureAsync(id);
            if (picture == null)
                return NotFound();

            var stream = await _pictureService.GetPictureStreamAsync(id);
            return File(stream, picture.ContentType);
        }
        public async Task<IActionResult> Details(int id)
        {
            var product = _productService.GetById(id);
            if (product == null)
            {
                return NotFound();
            }

            var pictureExists = await _pictureService.GetPictureAsync(id) != null;
            ViewBag.HasImage = pictureExists;
            ViewBag.ProductId = id;

            return View(product);
        }

        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            SetUserBillInViewBag();
            PopulateCategories();
            return View(new ProductModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(ProductModel model, IFormFile imageFile)
        {
            SetUserBillInViewBag();

            // Validazioni per l'immagine separata
            if (imageFile != null)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
                var extension = Path.GetExtension(imageFile.FileName).ToLower();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("", "Formato file non supportato. Usa JPG, PNG, GIF, BMP o WEBP.");
                }

                if (imageFile.Length > 10 * 1024 * 1024)
                {
                    ModelState.AddModelError("", "L'immagine non può superare 10MB");
                }
            }

            if (!ModelState.IsValid)
            {
                PopulateCategories();
                return View(model);
            }

            try
            {
                // Crea il prodotto
                _productService.AddProduct(model);

                // Ottieni l'ID (usa una delle soluzioni precedenti per ottenere l'ID)
                var allProducts = _productService.GetAll();
                var productId = allProducts.OrderByDescending(p => p.Id).FirstOrDefault()?.Id;

                if (productId.HasValue && imageFile != null && imageFile.Length > 0)
                {
                    await _pictureService.UploadProductPictureAsync(productId.Value, imageFile);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Errore durante la creazione del prodotto: " + ex.Message);
                PopulateCategories();
                return View(model);
            }
        }

        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            SetUserBillInViewBag(); 
            var product = _productService.GetById(id);
            if (product == null)
            {
                return NotFound();
            }
            PopulateCategories();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public IActionResult Edit(int id, ProductModel model)
        {
            SetUserBillInViewBag(); 
            if (id != model.Id)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                PopulateCategories();
                return View(model);
            }

            _productService.Update(model);
            return RedirectToAction(nameof(Index));
        }

        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            SetUserBillInViewBag(); 
            var product = _productService.GetById(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            _productService.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        private void PopulateCategories()
        {
            var categories = _categoryService.GetAll();
            var items = categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = string.IsNullOrWhiteSpace(c.Name) ? c.Type : $"{c.Name} - {c.Type}"
                })
                .ToList();
            ViewBag.CategoryId = items;
            ViewBag.HasCategories = categories.Any();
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