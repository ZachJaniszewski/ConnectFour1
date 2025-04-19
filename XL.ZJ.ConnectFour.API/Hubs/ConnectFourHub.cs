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

        // General message 
        public async Task SendMessage(string user, string message)
        {
            logger.LogWarning($"SendMessage: User: {user} {message}");
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        // Notify clients about a new game
        public async Task NotifyGameCreated(Guid gameId, string title)
        {
            logger.LogWarning($"NotifyGameCreated: GameId: {gameId} Title: {title}");
            await Clients.All.SendAsync("GameCreated", gameId, title);
        }

        // Notify about a player move
        public async Task NotifyPlayerMove(Guid gameId, int row, int column, int playerTurn)
        {
            logger.LogWarning($"NotifyPlayerMove: GameId: {gameId} Row: {row} Column: {column} PlayerTurn: {playerTurn}");
            await Clients.All.SendAsync("PlayerMoved", gameId, row, column, playerTurn);
        }

        // Notify about computer moves
        public async Task NotifyComputerMove(Guid gameId, int row, int column)
        {
            logger.LogWarning($"NotifyComputerMove: GameId: {gameId} Row: {row} Column: {column}");
            await Clients.All.SendAsync("ComputerMoved", gameId, row, column);
        }

        // Notify about game state updates
        public async Task NotifyGameStateChange(Guid gameId, string status, bool isWinner)
        {
            logger.LogWarning($"NotifyGameStateChange: GameId: {gameId} Status: {status} IsWinner: {isWinner}");
            await Clients.All.SendAsync("GameStateChanged", gameId, status, isWinner);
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