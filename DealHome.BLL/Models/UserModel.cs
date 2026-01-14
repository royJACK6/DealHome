using System.ComponentModel.DataAnnotations;

namespace DealHome.BLL.Models
{
    public class UserModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(16, MinimumLength = 3, ErrorMessage = "The password must be greater than 83and less than 16 characters.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        [MinimumAge(14, ErrorMessage = "You must be at least 14 years old.")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email is not valid.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(15, MinimumLength = 8, ErrorMessage = "The password must be greater than 8 and less than 15 characters.")]
        [RegularExpression(@"^(?=.*[A-Z]).*$", ErrorMessage = "The password must contain at least one uppercase character.")]
        public string Password { get; set; }
        public decimal Bill { get; set; }
    }
}
