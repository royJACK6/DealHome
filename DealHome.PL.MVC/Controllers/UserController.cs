using DealHome.BLL.Interfaces;
using DealHome.BLL.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Linq;
using System.Security.Claims;

namespace DealHome.PL.MVC.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        public IActionResult UserList()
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

        public IActionResult Delete(int id)
        {
            SetUserBillInViewBag(); 
            var user = _userService.GetById(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _userService.Delete(id);
            return Redirect("/User");
        }

        public IActionResult Edit(int id)
        {
            SetUserBillInViewBag(); 
            var user = _userService.GetById(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, UserModel model)
        {
            SetUserBillInViewBag(); 
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _userService.Update(model);
                return Redirect("/User");
            }
            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(UserModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var passwordHasher = new PasswordHasher<UserModel>();
            model.Password = passwordHasher.HashPassword(model, model.Password);

            _userService.Add(model);

            return Redirect("/User/Login");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginModel request)
        {
            
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            var user = _userService.GetAll().FirstOrDefault(u => u.Email == request.Email);

            if (user != null)
            {
                var passwordHasher = new PasswordHasher<UserModel>();
                var result = passwordHasher.VerifyHashedPassword(user, user.Password, request.Password);

                if (result == PasswordVerificationResult.Success)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                        new Claim(ClaimTypes.Name, user.Username ?? user.Email),
                        new Claim(ClaimTypes.Email, user.Email)
                    };
                    if ((user.Username?.Equals("Admin007", StringComparison.OrdinalIgnoreCase) ?? false)
                        && (user.Email?.Equals("admin@gmail.com", StringComparison.OrdinalIgnoreCase) ?? false)
                        && request.Password == "AdminAdmin")
                    {
                        claims.Add(new Claim(ClaimTypes.Role, "Admin"));
                    }
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);
                    HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal).Wait();

                    return Redirect("/");
                }
            }

            ModelState.AddModelError(string.Empty, "Email o password non corretti.");
            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).Wait();
            return Redirect("/");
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
        
        public IActionResult AddFunds()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login");
            }

            SetUserBillInViewBag();

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login");
            }

            var user = _userService.GetById(int.Parse(userId));
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddFunds(int id, string amount)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login");
            }

            if (!decimal.TryParse(amount, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal parsedAmount))
            {
                ViewBag.ErrorMessage = "Inserisci un importo valido.";
                SetUserBillInViewBag();
                var user = _userService.GetById(id);
                return View(user);
            }

            if (parsedAmount < 5)
            {
                ViewBag.ErrorMessage = "L'importo deve essere maggiore di 5.";
                SetUserBillInViewBag();
                var user = _userService.GetById(id);
                return View(user);
            }

            try
            {
                var user = _userService.GetById(id);
                if (user == null)
                {
                    return NotFound();
                }

                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != id.ToString())
                {
                    return Forbid();
                }

                user.Bill += parsedAmount;
                _userService.UpdateBill(user);

                ViewBag.SuccessMessage = $"Fondi aggiunti con successo! Nuovo saldo: €{user.Bill:0.00}";
                SetUserBillInViewBag();
                return View(user);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Si è verificato un errore durante l'aggiunta dei fondi.";
                SetUserBillInViewBag();
                var user = _userService.GetById(id);
                return View(user);
            }
        }

        public IActionResult Profile()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login");
            }

            SetUserBillInViewBag();

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login");
            }

            var user = _userService.GetById(int.Parse(userId));
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(int userId, string oldPassword, string newPassword, string confirmPassword)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login");
            }

            SetUserBillInViewBag();

            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId != userId.ToString())
            {
                return Forbid();
            }

            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                TempData["PasswordError"] = "Tutti i campi sono obbligatori";
                return RedirectToAction("Profile");
            }

            if (newPassword != confirmPassword)
            {
                TempData["PasswordError"] = "Le password non coincidono";
                return RedirectToAction("Profile");
            }

            if (newPassword.Length < 6)
            {
                TempData["PasswordError"] = "La password deve essere di almeno 6 caratteri";
                return RedirectToAction("Profile");
            }

            try
            {
                var user = _userService.GetById(userId);
                if (user == null)
                {
                    return NotFound();
                }

                var passwordHasher = new PasswordHasher<UserModel>();
                var result = passwordHasher.VerifyHashedPassword(user, user.Password, oldPassword);

                if (result != PasswordVerificationResult.Success)
                {
                    TempData["PasswordError"] = "Password attuale non corretta";
                    return RedirectToAction("Profile");
                }

                user.Password = passwordHasher.HashPassword(user, newPassword);
                _userService.Update(user);

                TempData["PasswordChanged"] = true;
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                TempData["PasswordError"] = "Si è verificato un errore durante il cambio password";
                return RedirectToAction("Profile");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteAccount(int userId, string confirmPassword)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login");
            }

            SetUserBillInViewBag();

            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId != userId.ToString())
            {
                return Forbid();
            }

            if (string.IsNullOrEmpty(confirmPassword))
            {
                TempData["DeleteError"] = "La password di conferma è obbligatoria";
                return RedirectToAction("Profile");
            }

            try
            {
                var user = _userService.GetById(userId);
                if (user == null)
                {
                    return NotFound();
                }

                var passwordHasher = new PasswordHasher<UserModel>();
                var result = passwordHasher.VerifyHashedPassword(user, user.Password, confirmPassword);

                if (result != PasswordVerificationResult.Success)
                {
                    TempData["DeleteError"] = "Password non corretta";
                    return RedirectToAction("Profile");
                }

                _userService.Delete(userId);

                HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

                TempData["AccountDeleted"] = true;
                return RedirectToAction("Index", "Product");
            }
            catch (Exception ex)
            {
                TempData["DeleteError"] = "Si è verificato un errore durante l'eliminazione dell'account";
                return RedirectToAction("Profile");
            }
        }
    }
}