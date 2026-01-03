using Whiteboard.Server.Models;
namespace Whiteboard.Server.Services;

public interface IWhiteBoardStateService
{
    void AddStroke(string roomId, StrokeDto stroke);
    void Clear(string roomId);
    IReadOnlyList<StrokeDto> GetStrokes(string roomId);

}