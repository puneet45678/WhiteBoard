using Whiteboard.Server.Models;

namespace Whiteboard.Server.Services;

public interface IGameStateService
{
    string? GetCurrentDrawer(string roomId);
    bool IsDrawer(string roomId, string connectionId);
    void StartRound(string roomId);
    void EndRound(string roomId);
    void RemoveRoom(string roomId);
    GameRoundStateDto? GetPublicState(string roomId);
    bool IsCorrectGuess(string roomId, string guess);

    string?  GetCurrentWord(string roomId);



}