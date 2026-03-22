using System.ComponentModel.DataAnnotations;

namespace Scope.DTOs.Admin
{
    public class CreateEventDto
    {
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public DateTime EventDate { get; set; }
    }
}
