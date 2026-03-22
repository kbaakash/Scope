using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Scope.Models
{
    [Index(nameof(UserId), IsUnique = true)]
    public class Teacher
    {
        public int Id { get; set; }

        [Required]
        public int SchoolId { get; set; }

        [Required]
        public int UserId { get; set; }

        public User User { get; set; }
    }
}
