using System.ComponentModel.DataAnnotations;

namespace Scope.DTOs.Admin
{
    public class CreateSectionDto
    {
        [Required]
        public int ClassId { get; set; }

        [Required]
        public string Name { get; set; }
    }
}
