using DealHome.BLL.Interfaces;
using DealHome.BLL.Models;
using DealHome.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Documents;
using System.Security.Claims;

namespace DealHome.PL.MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUserService _userService;

        public HomeController(IUserService userService)
        {
            _userService = userService;
        }

        public IActionResult Index()
        {
            SetUserBillInViewBag();
            var users = _userService.GetAll();

            if (users == null)
            {
                users = new List<UserModel>();
            }

            return View(users);
        }
        public IActionResult Details(int id)
        {
            SetUserBillInViewBag();
            var user = _userService.GetById(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        public IActionResult Privacy()
        {
            SetUserBillInViewBag();
            return View();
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