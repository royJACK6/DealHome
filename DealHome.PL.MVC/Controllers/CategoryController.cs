using DealHome.BLL.Interfaces;
using DealHome.BLL.Models;
using DealHome.BLL.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DealHome.PL.MVC.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IUserService _userService;

        public CategoryController(ICategoryService categoryService, IUserService userService)
        {
            _categoryService = categoryService;
            _userService = userService;
        }

        public IActionResult Index()
        {
            SetUserBillInViewBag(); 
            var categories = _categoryService.GetAll();
            return View(categories);
        }

        public IActionResult Details(int id)
        {
            SetUserBillInViewBag(); 
            var category = _categoryService.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            SetUserBillInViewBag(); 
            return View(new CategoryModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public IActionResult Create(CategoryModel model)
        {
            SetUserBillInViewBag(); 
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            _categoryService.Add(model);
            return RedirectToAction(nameof(Index));
        }

        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            SetUserBillInViewBag(); 
            var category = _categoryService.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public IActionResult Edit(int id, CategoryModel model)
        {
            SetUserBillInViewBag(); 
            if (id != model.Id)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            _categoryService.Update(model);
            return RedirectToAction(nameof(Index));
        }

        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            SetUserBillInViewBag(); 
            var category = _categoryService.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
           
            _categoryService.Delete(id);
            return RedirectToAction(nameof(Index));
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