using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Scope.Models
{
    [Index(nameof(SchoolId), nameof(RollNumber), IsUnique = true)]
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public int SchoolId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int ClassId { get; set; }

        [Required]
        public int SectionId { get; set; }

        [Required, MaxLength(20)]
        public string RollNumber { get; set; }

        public User User { get; set; }
    }
}
