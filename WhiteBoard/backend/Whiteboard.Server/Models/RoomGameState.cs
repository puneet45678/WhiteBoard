public class RoomGameState
{
    public int CurrentDrawerIndex { get; set; } = 0;
    public bool IsRoundActive { get; set; }

    public string? CurrentWord { get; set; }
    public DateTime? RoundEndTime { get; set; }
}