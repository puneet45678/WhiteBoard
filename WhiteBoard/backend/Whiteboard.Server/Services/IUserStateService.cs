using Whiteboard.Server.Models;

namespace Whiteboard.Server.Services;

public interface IUserStateService
{
    void AddUser(string connectionId , string userName);
    void RemoveUser(string connectionId);

    UserConnection ? GetUser(string ConnectionId);
}