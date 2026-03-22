using System.ComponentModel.DataAnnotations;

namespace Scope.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        public int SchoolId { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public DateTime EventDate { get; set; }

        [Required]
        public int CreatedBy { get; set; }
    }
}
