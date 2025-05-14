using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using XL.ZJ.ConnectFour.PL.Data;
using XL.ZJ.ConnectFour.PL.Entities;

namespace XL.ZJ.ConnectFour.API.Hubs
{
    public class ConnectFourHub : Hub
    {
        private readonly ILogger<ConnectFourHub> logger;
        private readonly DbContextOptions<ConnectFourEntities> _dbOptions;

        public ConnectFourHub(ILogger<ConnectFourHub> logger, DbContextOptions<ConnectFourEntities> dbOptions)
        {
            this.logger = logger;
            _dbOptions = dbOptions;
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

        // NEW METHOD: Record game result
        public async Task RecordGameResult(string playerId, string result)
        {
            logger.LogWarning($"RecordGameResult: PlayerId: {playerId} Result: {result}");

            // Validate playerId is a valid GUID
            if (!Guid.TryParse(playerId, out Guid playerGuid))
            {
                logger.LogError($"RecordGameResult: Invalid player ID format: {playerId}");
                await Clients.Caller.SendAsync("ErrorMessage", "Invalid player ID format");
                return;
            }

            try
            {
                using (var context = new ConnectFourEntities(_dbOptions))
                {
                    var player = await context.tblPlayers.FindAsync(playerGuid);
                    if (player == null)
                    {
                        logger.LogError($"RecordGameResult: Player not found: {playerId}");
                        await Clients.Caller.SendAsync("ErrorMessage", "Player not found");
                        return;
                    }

                    switch (result.ToLower())
                    {
                        case "win":
                            player.Wins++;
                            break;
                        case "loss":
                            player.Losses++;
                            break;
                        case "draw":
                            player.Draws++;
                            break;
                        default:
                            logger.LogError($"RecordGameResult: Invalid result type: {result}");
                            await Clients.Caller.SendAsync("ErrorMessage", "Invalid result type");
                            return;
                    }

                    context.tblPlayers.Update(player);
                    await context.SaveChangesAsync();

                    logger.LogInformation($"RecordGameResult: Stats updated for player {playerId}: {result}");
                    await Clients.Caller.SendAsync("StatsUpdated", new
                    {
                        Wins = player.Wins,
                        Losses = player.Losses,
                        Draws = player.Draws
                    });
                }
            }
            catch (Exception ex)
            {
                logger.LogError($"RecordGameResult error: {ex.Message}");
                await Clients.Caller.SendAsync("ErrorMessage", "Error updating stats");
            }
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