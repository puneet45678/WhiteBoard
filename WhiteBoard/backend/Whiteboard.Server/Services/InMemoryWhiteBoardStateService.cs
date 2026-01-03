using System.Collections.Concurrent;
using Whiteboard.Server.Models;
namespace Whiteboard.Server.Services;

public class InMemoryWhiteBoardStateService : IWhiteBoardStateService
{
    private readonly ConcurrentDictionary<string , List<StrokeDto>> _boards = new();

    public void AddStroke(string roomId , StrokeDto stroke)
    {
        var strokes = _boards.GetOrAdd(roomId , _=> new List<StrokeDto>());
        lock (strokes)
        {
            strokes.Add(stroke);
        }
    }

    public IReadOnlyList<StrokeDto> GetStrokes(string roomId)
    {
        if(_boards.TryGetValue(roomId , out var strokes))
        {
            lock (strokes)
            {
                return strokes.ToList();
            }
        }

        return Array.Empty<StrokeDto>();
    }

    public void Clear(string roomId)
    {
        _boards.TryRemove(roomId, out _);
    }
}