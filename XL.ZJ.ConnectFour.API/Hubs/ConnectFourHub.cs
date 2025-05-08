using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.API.Hubs
{
    public class ConnectFourHub : Hub
    {
        private readonly ILogger<ConnectFourHub> logger;

        public ConnectFourHub(ILogger<ConnectFourHub> logger)
        {
            this.logger = logger;
        }

        public async Task SendMessage(string user, string message)
        {
            logger.LogWarning($"SendMessage: User: {user} {message}");
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        // Create a new game
        public async Task CreateGame(int gameId)
        {
            logger.LogWarning($"CreateGame: GameId: {gameId}");
            await Groups.AddToGroupAsync(Context.ConnectionId, gameId.ToString());
            await Clients.Caller.SendAsync("GameCreated", gameId);
        }

        // Join an existing game
        public async Task JoinGame(int gameId)
        {
            logger.LogWarning($"JoinGame: GameId: {gameId}");
            await Groups.AddToGroupAsync(Context.ConnectionId, gameId.ToString());
            await Clients.Group(gameId.ToString()).SendAsync("PlayerJoined", gameId);
        }

        // Make a move
        public async Task MakeMove(int gameId, int column)
        {
            logger.LogWarning($"MakeMove: GameId: {gameId} Column: {column}");
            await Clients.OthersInGroup(gameId.ToString()).SendAsync("PlayerMoved", gameId, column);
        }

        // Handle client connections
        public override async Task OnConnectedAsync()
        {
            logger.LogWarning($"OnConnectedAsync: ConnectionId: {Context.ConnectionId}");
            await Clients.All.SendAsync("UserConnected", Context.ConnectionId);
            await base.OnConnectedAsync();
        }

        // Handle client disconnections
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            logger.LogWarning($"OnDisconnectedAsync: ConnectionId: {Context.ConnectionId} Exception: {exception?.Message ?? "None"}");
            await Clients.All.SendAsync("UserDisconnected", Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }
    }
}