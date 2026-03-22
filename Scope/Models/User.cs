using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Scope.Models
{
    [Index(nameof(SchoolId), nameof(Username), IsUnique = true)]
    public class User
    {
        public int Id { get; set; }

        [Required]
        public int SchoolId { get; set; }

        [Required, MaxLength(50)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required, MaxLength(20)]
        public string Role { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }

        public School School { get; set; }
    }
}
