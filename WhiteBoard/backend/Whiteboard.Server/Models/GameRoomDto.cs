namespace Whiteboard.Server.Models;

public class GameRoundStateDto
{
    public string RoomId { get; set; } = default!;
    public string? DrawerConnectionId { get; set; }
    public bool IsActive { get; set; }
    public DateTime RoundEndTime { get; set; }
    public string MaskedWord { get; set; } = "";
}