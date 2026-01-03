namespace Whiteboard.Server.Models;

public class PointDto
{
    public float X { get; set; }
    public float Y { get; set; }
}

public class StrokeDto
{
    public string StrokeId { get; set; } = Guid.NewGuid().ToString();
    public string Color { get; set; } = "#000000";
    public float Width { get; set; } = 2;
    public List<PointDto> Points { get; set; } = new();
    public string? UserId { get; set; }
}