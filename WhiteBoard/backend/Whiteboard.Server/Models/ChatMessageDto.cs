namespace Whiteboard.Server.Models;

public class ChatMessageDto
{
    public string UserName { get; set; } = "";
    public string Color { get; set; } = "";
    public string Message { get; set; } = "";
    public DateTime Timestamp { get; set; }
    
}