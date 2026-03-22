using System.ComponentModel.DataAnnotations;

namespace Scope.DTOs.Teacher
{
    public class CreateHomeworkDto
    {
        [Required]
        public int ClassId { get; set; }

        [Required]
        public int SectionId { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public DateTime DueDate { get; set; }
    }
}
