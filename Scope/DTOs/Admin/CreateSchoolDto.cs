using System.ComponentModel.DataAnnotations;

namespace Scope.DTOs.Admin
{
    public class CreateSchoolDto
    {
            [Required, MaxLength(100)]
            public string Name { get; set; }

            [Required, MaxLength(20)]
            public string Code { get; set; }

            [Required]
            public string AdminUsername { get; set; }

            [Required]
            public string AdminPassword { get; set; }

            [Required]
            public string AdminName { get; set; }
    }
    
}
