using System.ComponentModel.DataAnnotations;

namespace Scope.Models
{
    public class Homework
    {
        public int Id { get; set; }

        [Required]
        public int SchoolId { get; set; }

        [Required]
        public int ClassId { get; set; }

        [Required]
        public int SectionId { get; set; }

        [Required]
        public int TeacherId { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public DateTime DueDate { get; set; }
    }
}
