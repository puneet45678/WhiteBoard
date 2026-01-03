using System.Collections.Concurrent;
namespace Whiteboard.Server.Services;

public class InMemoryRoomStateService : IRoomStateService
{
    private readonly ConcurrentDictionary<string , HashSet<string>> _rooms = new();
    private readonly ConcurrentDictionary<string, HashSet<string>> _connectionRooms = new();

    public void AddUser(string roomId , string connectionId)
    {
        var users = _rooms.GetOrAdd(roomId , _ => new HashSet<string>());
        var rooms = _connectionRooms.GetOrAdd(connectionId, _ => new HashSet<string>());

        lock (users)
        {
            users.Add(connectionId);
        }

        lock (rooms)
        {
            rooms.Add(roomId);
        }
    }

    public void RemoveUser(string roomId , string connectionId)
    {
        if(_rooms.TryGetValue(roomId , out var users))
        {
            lock (users)
            {
                users.Remove(connectionId);
                if(users.Count == 0)
                {
                    _rooms.TryRemove(roomId , out _);
                }
            }
        }
        if (_connectionRooms.TryGetValue(connectionId, out var rooms))
        {
            lock (rooms)
            {
                rooms.Remove(roomId);
                if (rooms.Count == 0)
                {
                    _connectionRooms.TryRemove(connectionId, out _);
                }
            }
        }
    }
    public IReadOnlyList<string> GetUsers(string roomId)
    {
        if (_rooms.TryGetValue(roomId, out var users))
        {
            lock (users)
            {
                return users.ToList();
            }
        }

        return Array.Empty<string>();
    }

    public IReadOnlyList<string> GetRoomsForConnection(string connectionId)
    {
        if(_connectionRooms.TryGetValue(connectionId , out var rooms))
        {
            lock (rooms)
            {
                return rooms.ToList();
            }
        }
        return Array.Empty<string>();
        
    }

    public bool IsUserInRoom(string roomId, string connectionId)
    {
        if (_rooms.TryGetValue(roomId, out var users))
        {
            lock (users)
            {
                return users.Contains(connectionId);
            }
        }
        return false;
    }
    
}