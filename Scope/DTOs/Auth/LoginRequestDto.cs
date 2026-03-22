using System.ComponentModel.DataAnnotations;

namespace Scope.DTOs.Auth
{
    public class LoginRequestDto
    {
        [Required]
        public string SchoolCode { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
