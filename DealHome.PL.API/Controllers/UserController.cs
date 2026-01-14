using DealHome.BLL.Interfaces;
using DealHome.BLL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DealHome.PL.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var users = _userService.GetAll()
                .Select(user => new
                {
                    id = user.Id,
                    name = user.Name,
                    surname = user.Surname,
                    username = user.Username,
                    birthDate = user.BirthDate,
                    email = user.Email,
                    bill = user.Bill
                }).ToList();
            return Ok(users);
        }

        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            var user = _userService.GetById(id);
            if (user == null)
            {
                return NotFound();
            }

            var userResponse = new
            {
                id = user.Id,
                name = user.Name,
                surname = user.Surname,
                username = user.Username,
                birthDate = user.BirthDate,
                email = user.Email,
                bill = user.Bill
            };

            return Ok(userResponse);
        }

        [HttpPost("Register")]
        public IActionResult Add(UserModel model)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var passwordHasher = new PasswordHasher<UserModel>();
            model.Password = passwordHasher.HashPassword(model, model.Password);

            _userService.Add(model);
            return Ok(new { message = "User registered successfully" });
        }

        [HttpPost("Login")]
        public IActionResult Login(LoginModel request)
        {
            var user = _userService.GetAll().FirstOrDefault(u => u.Email == request.Email);

            if (user == null)
            {
                return Unauthorized(new { message = "Incorrect mail or password" });
            }

            var passwordHasher = new PasswordHasher<UserModel>();
            var result = passwordHasher.VerifyHashedPassword(user, user.Password, request.Password);

            if (result == PasswordVerificationResult.Success)
            {
                return Ok(new { message = "User connected correctly" });
            }
            else
            {
                return Unauthorized(new { message = "Incorrect mail or password" });
            }
        }

        [HttpPut("Update")]
        public IActionResult Update(UserModel model)
        {
            _userService.Update(model);
            return Ok();
        }

        [HttpDelete("DeleteById/{id}")]
        public IActionResult DeleteById(int id)
        {
            _userService.Delete(id);
            return Ok();
        }
    }
}
