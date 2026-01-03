using Whiteboard.Server.Models;

namespace Whiteboard.Server.Services;

public interface IChatStateService
{
    void AddMessage(string roomId , ChatMessageDto message);

    IReadOnlyList<ChatMessageDto> GetMessages (string roomId);
}