using System.ComponentModel;
using System.Net.WebSockets;
using Microsoft.AspNetCore.SignalR;
using Microsoft.VisualBasic;
using Whiteboard.Server.Models;
using Whiteboard.Server.Services;
namespace Whiteboard.Server.Hubs;

public class DrawHub : Hub
{
    private readonly IRoomStateService _roomstate;
    private readonly IWhiteBoardStateService _whiteboard;
    private readonly IUserStateService _users;

    private readonly IChatStateService _chats;
    public readonly IGameStateService _games;

    public DrawHub(IRoomStateService roomstate , IWhiteBoardStateService whiteboard , IUserStateService userStateService , IChatStateService chats , IGameStateService games)
    {
        _roomstate = roomstate;
        _whiteboard = whiteboard;
        _users = userStateService;
        _chats = chats;
        _games=games;

    }
    public override Task OnConnectedAsync() => base.OnConnectedAsync();
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var user = _users.GetUser(Context.ConnectionId);
        var rooms = _roomstate.GetRoomsForConnection(Context.ConnectionId);
        foreach (var roomId in rooms)
        {
            _roomstate.RemoveUser(roomId, Context.ConnectionId);
            if(_games.IsDrawer(roomId , Context.ConnectionId))
            {
                _games.EndRound(roomId);
                _games.StartRound(roomId);

                await Clients.Group(roomId)
                .SendAsync("GameStateUpdated",
                    _games.GetPublicState(roomId));

            }
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
            await Clients.Group(roomId).SendAsync("UserLeft", user?.UserName);
        }

        await base.OnDisconnectedAsync(exception);
    }
    public Task RegisterUser(string userName)
    {
        _users.AddUser(Context.ConnectionId, userName);
        return Task.CompletedTask;
    }

    public async Task JoinRoom(string roomId)
    {
        var user = _users.GetUser(Context.ConnectionId)
        ?? throw new HubException("User not registered");
        _roomstate.AddUser(roomId, Context.ConnectionId);

        await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
        
        if (_roomstate.GetUsers(roomId).Count == 1)
        {
            await StartRoundAndNotify(roomId);
        }
        else
        {
            await Clients.Caller.SendAsync(
                "GameStateUpdated",
                _games.GetPublicState(roomId)
            );

            // If caller is the drawer, resend the word
            var drawer = _games.GetCurrentDrawer(roomId);
            if (drawer == Context.ConnectionId)
            {
                var word = _games.GetCurrentWord(roomId);
                if (word != null)
                {
                    await Clients.Caller.SendAsync("ReceiveWordToDraw", word);
                }
            }
        }

      

        var strokes = _whiteboard.GetStrokes(roomId);
        await Clients.Caller.SendAsync("LoadCanvas" , strokes);
        await Clients.OthersInGroup(roomId).SendAsync("UserJoined", new
        {
            user.UserName,
            user.Color
        });
        var messages = _chats.GetMessages(roomId);
        await Clients.Caller.SendAsync("LoadChat" , messages);
    }

    public async Task LeaveRoom(string roomId)
    {
        _roomstate.RemoveUser(roomId, Context.ConnectionId);

        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
        await Clients.Group(roomId).SendAsync("UserLeft", Context.ConnectionId);
        var drawer = _games.GetCurrentDrawer(roomId);
        if(drawer == Context.ConnectionId)
        {
            _games.EndRound(roomId);
            var word = _games.GetCurrentWord(roomId);
            await Clients.Group(roomId).SendAsync("RoundEnded", new
                {
                    Word = word
                });
            await StartRoundAndNotify(roomId);

        }
    }
    private async Task StartRoundAndNotify(string roomId)
    {
        _games.StartRound(roomId);

        var drawer = _games.GetCurrentDrawer(roomId);
        var word = _games.GetCurrentWord(roomId);

        // Send masked state to everyone
        await Clients.Group(roomId)
            .SendAsync("GameStateUpdated",
                _games.GetPublicState(roomId));

        // Send actual word ONLY to drawer
        if (drawer != null && word != null)
        {
            await Clients.Client(drawer)
                .SendAsync("ReceiveWordToDraw", word);
        }
    }


    public async Task SendStroke(string roomId, StrokeDto strokeJson)
    {
        if (!_roomstate.IsUserInRoom(roomId , Context.ConnectionId))
        {
            throw new HubException("You are not in the room");
        }
        var drawer = _games.GetCurrentDrawer(roomId);

        if(drawer != Context.ConnectionId) return ;
        _whiteboard.AddStroke(roomId, strokeJson);

        await Clients.OthersInGroup(roomId).SendAsync("ReceiveStroke", strokeJson);
    }

    public async Task ClearCanvas(string roomId)
    {
        if (!_roomstate.IsUserInRoom(roomId , Context.ConnectionId))
        {
            throw new HubException("You are not in the room");
        }
        _whiteboard.Clear(roomId);
        await Clients.Group(roomId).SendAsync("ClearCanvas");
    }

    public async Task SendGuess(string roomId, string playerId, string guess)
    {
        await Clients.Group(roomId).SendAsync("ReceiveGuess", playerId, guess);
    }

    public async Task SendMessage(string roomId , string message)
    {
        var user = _users.GetUser(Context.ConnectionId) ?? throw new Exception("User not Registered");

        var messageDto = new ChatMessageDto
        {
            UserName = user.UserName,
            Color = user.Color,
            Message = message,
            Timestamp = DateTime.Now
        };

        _chats.AddMessage(roomId , messageDto);

        await Clients.Group(roomId).SendAsync("ReceiveMessage" , messageDto );

        if(_games.IsCorrectGuess(roomId , message))
        {
            await Clients.Group(roomId)
            .SendAsync("CorrectGuess", new
            {
                user.UserName,
                Guess = message
            });

            //TODO : WE will end only after time ends or everybody guesses correctly 
            _games.EndRound(roomId);

            await Clients.Group(roomId)
                .SendAsync("GameStateUpdated",
                    _games.GetPublicState(roomId));

            return;
        }

        
    }
}