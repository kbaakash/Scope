using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Scope.Models
{
    [Index(nameof(StudentId), nameof(Date), IsUnique = true)]
    public class Attendance
    {
        public int Id { get; set; }

        [Required]
        public int SchoolId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required, MaxLength(10)]
        public string Status { get; set; }

        [Required]
        public int MarkedBy { get; set; }
    }
}
