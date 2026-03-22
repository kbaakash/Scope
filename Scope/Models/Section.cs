using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Scope.Models
{
    [Index(nameof(ClassId), nameof(Name), IsUnique = true)]
    public class Section
    {
        public int Id { get; set; }

        [Required]
        public int SchoolId { get; set; }

        [Required]
        public int ClassId { get; set; }

        [Required, MaxLength(10)]
        public string Name { get; set; }
    }
}
