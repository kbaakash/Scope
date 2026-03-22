using System.ComponentModel.DataAnnotations;

namespace Scope.DTOs.Teacher
{
    public class CreateTimetableDto
    {
        [Required]
        public int ClassId { get; set; }

        [Required]
        public int SectionId { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public int TeacherId { get; set; }

        [Required]
        public string Day { get; set; }

        [Required]
        public string TimeSlot { get; set; }
    }
}
