using System.ComponentModel.DataAnnotations;

namespace Scope.DTOs.Chat
{
    public class SendMessageDto
    {
        [Required]
        public int ReceiverId { get; set; }

        [Required]
        public string Message { get; set; }
    }
}
