using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Scope.Models
{
    [Index(nameof(ClassId), nameof(SectionId), nameof(Day), nameof(TimeSlot), IsUnique = true)]
    public class Timetable
    {
        public int Id { get; set; }

        [Required]
        public int SchoolId { get; set; }

        [Required]
        public int ClassId { get; set; }

        [Required]
        public int SectionId { get; set; }

        [Required, MaxLength(50)]
        public string Subject { get; set; }

        [Required]
        public int TeacherId { get; set; }

        [Required, MaxLength(10)]
        public string Day { get; set; }

        [Required, MaxLength(20)]
        public string TimeSlot { get; set; }
    }
}
