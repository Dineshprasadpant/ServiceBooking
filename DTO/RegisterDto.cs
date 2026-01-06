using System.ComponentModel.DataAnnotations;

namespace ServiceBooking.API.DTO
{
    public class RegisterDto
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [MinLength(6)]
        public string Password { get; set; }
        public string Role { get; set; }= "Customer";
    }
}
