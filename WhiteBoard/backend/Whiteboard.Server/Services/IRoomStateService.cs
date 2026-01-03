namespace Whiteboard.Server.Services;
public interface IRoomStateService
{
    void AddUser(string roomId, string connectionId);
    void RemoveUser(string roomId, string connectionId);

    IReadOnlyList<string> GetUsers(string roomId);

    IReadOnlyList<string> GetRoomsForConnection(string connectionId);

    bool IsUserInRoom(string roomId, string connectionId);

}