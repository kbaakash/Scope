using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace Scope.Models
{
    [Index(nameof(Code), IsUnique = true)]
    public class School
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, MaxLength(20)]
        public string Code { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime AcademicStartDate { get; set; }

        [Required]
        public DateTime AcademicEndDate { get; set; }

        [Required, MaxLength(20)]
        public bool Status { get; set; }
    }
}

