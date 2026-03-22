using System.ComponentModel.DataAnnotations;

namespace Scope.DTOs.Admin
{
    public class CreateTeacherDto
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Name { get; set; }
    }
}
