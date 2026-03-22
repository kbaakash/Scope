using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Scope.Models
{
    [Index(nameof(SchoolId), nameof(Name), IsUnique = true)]
    public class Class
    {
        public int Id { get; set; }

        [Required]
        public int SchoolId { get; set; }

        [Required, MaxLength(20)]
        public string Name { get; set; }
    }
}
