using System.ComponentModel.DataAnnotations;

namespace Scope.Models
{
    public class Message
    {
        public int Id { get; set; }

        [Required]
        public int SchoolId { get; set; }

        [Required]
        public int SenderId { get; set; }

        [Required]
        public int ReceiverId { get; set; }

        [Required]
        public string Text { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
