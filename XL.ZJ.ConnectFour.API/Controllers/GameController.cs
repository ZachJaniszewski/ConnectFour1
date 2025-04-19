namespace XL.ZJ.ConnectFour.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : GenericController<Game, GameManager, ConnectFourEntities>
    {
        private readonly IHubContext<ConnectFourHub> _hubContext;

        public GameController(
            ILogger<GameController> logger,
            DbContextOptions<ConnectFourEntities> options,
            IHubContext<ConnectFourHub> hubContext)
            : base(logger, options)
        {
            _hubContext = hubContext;
        }

        [NonAction]
        public async Task NotifyGameCreated(Guid gameId, string title)
        {
            await _hubContext.Clients.All.SendAsync("GameCreated", gameId, title);
        }

        // Helper method to send SignalR notification after a game state changes
        [NonAction]
        public async Task NotifyGameStateChanged(Guid gameId, string status, bool isWinner)
        {
            await _hubContext.Clients.All.SendAsync("GameStateChanged", gameId, status, isWinner);
        }
    }
}