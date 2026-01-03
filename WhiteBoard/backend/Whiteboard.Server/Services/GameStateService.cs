using System.Collections.Concurrent;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Whiteboard.Server.Models;

namespace Whiteboard.Server.Services;

public class GameStateService : IGameStateService
{
    public readonly ConcurrentDictionary<string , RoomGameState> _games = new();
    private readonly List<string> _words = new()
    {
        "apple", "house", "car", "dog", "computer"
    };
    IRoomStateService _rooms;
    public GameStateService(IRoomStateService rooms)
    {
        _rooms = rooms;
        
    }
    public string? GetCurrentDrawer(string roomId)
    {
        var users = _rooms.GetUsers(roomId);
        if(users.Count ==0) return null;
        var state = _games.GetOrAdd(roomId, _ => new RoomGameState());
        return users[state.CurrentDrawerIndex % users.Count];
    }
    public bool IsDrawer(string roomId , string connectionId)
    {
        var drawer = GetCurrentDrawer(roomId);
        return drawer == connectionId;
        
    }

    public void StartRound(string roomId)
    {
        var users = _rooms.GetUsers(roomId);
        if(users.Count==0) return;
        var state =_games.GetOrAdd(roomId , _=> new RoomGameState());
        state.IsRoundActive = true;
        state.CurrentDrawerIndex %= users.Count;
        state.RoundEndTime = DateTime.UtcNow.AddSeconds(60);
        state.CurrentWord = _words[Random.Shared.Next(_words.Count)];
    }

    public void EndRound(string roomId)
    {
        if (!_games.TryGetValue(roomId, out var state)) return;
        state.CurrentWord = null;
        state.RoundEndTime =null; 
        state.CurrentDrawerIndex++;
        state.IsRoundActive = false;
        
    }
    public void RemoveRoom(string roomId)
    {
        _games.TryRemove(roomId, out _);
    }
    public GameRoundStateDto? GetPublicState(string roomId)
    {
        if (!_games.TryGetValue(roomId, out var state)) return null;

        return new GameRoundStateDto
        {
            RoomId = roomId,
            DrawerConnectionId = GetCurrentDrawer(roomId),
            IsActive = state.IsRoundActive,
            RoundEndTime = state.RoundEndTime ?? DateTime.MinValue,
            MaskedWord = new string('_', state.CurrentWord!.Length)
        };
    }

    public bool IsCorrectGuess(string roomId, string guess)
    {
        if (!_games.TryGetValue(roomId, out var state)) return false;
        if (!state.IsRoundActive || state.CurrentWord == null) return false;

        return string.Equals(
            state.CurrentWord,
            guess.Trim(),
            StringComparison.OrdinalIgnoreCase
        );
    }

        public string? GetCurrentWord(string roomId)
        {
            if (!_games.TryGetValue(roomId, out var game))
                return null;

            return game.CurrentWord;
        }
}