using System.ComponentModel.DataAnnotations;

namespace Scope.DTOs.Admin
{
    public class CreateStudentDto
    {
        [Required, MaxLength(100)]
        public string Username { get; set; }

        [Required, MaxLength(100)]
        public string Password { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required]
        public int ClassId { get; set; }

        [Required]
        public int SectionId { get; set; }

        [Required, MaxLength(20)]
        public string RollNumber { get; set; }
    }
}
