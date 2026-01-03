using System.Collections.Concurrent;
using Whiteboard.Server.Models;

namespace Whiteboard.Server.Services;

public class InMemoryUserStateService : IUserStateService
{
    private readonly ConcurrentDictionary<string, UserConnection> _connections = new();
    public void AddUser(string connectionId, string userName)
    {
        var user = new UserConnection
        {
            ConnectionId = connectionId,
            UserName = userName,
            Color = GEnerateColor()
        };
        _connections[connectionId] = user;
    }

    public void RemoveUser(string connectionId)
    {
        _connections.TryRemove(connectionId, out _);
    }

    public UserConnection? GetUser(string connectionId)
    {
        _connections.TryGetValue(connectionId, out var userConnection);
        return userConnection;
    }

    public string GEnerateColor()
    {
        var random = new Random();
        return String.Format("#{0:X6}", random.Next(0x1000000));
    }
}