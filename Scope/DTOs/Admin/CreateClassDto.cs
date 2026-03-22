using System.ComponentModel.DataAnnotations;

namespace Scope.DTOs.Admin
{
    public class CreateClassDto
    {
        [Required]
        public string Name { get; set; }
    }
}
