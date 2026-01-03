using System.Collections.Concurrent;
using Whiteboard.Server.Models;

namespace Whiteboard.Server.Services;

public class ChatStateService : IChatStateService
{
    public readonly ConcurrentDictionary<string , List<ChatMessageDto>> _messages = new();

    public void AddMessage(string roomId , ChatMessageDto message)
    {
        var list = _messages.GetOrAdd(roomId , _=> new List<ChatMessageDto>());
        lock (list)
        {
            list.Add(message);
        }
    }

    public IReadOnlyList<ChatMessageDto> GetMessages(string roomId)
    {
        if (_messages.TryGetValue(roomId, out var list))
        {
            lock (list)
            {
                return list.ToList();
            }
        }
        return Array.Empty<ChatMessageDto>();
    }
    
}