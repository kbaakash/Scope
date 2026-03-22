namespace Scope.DTOs.Chat
{
    public class MessageResponseDto
    {
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
