namespace XL.ZJ.ConnectFour.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoveController : GenericController<Move, MoveManager, ConnectFourEntities>
    {
        private readonly IHubContext<ConnectFourHub> _hubContext;

        public MoveController(
            ILogger<MoveController> logger,
            DbContextOptions<ConnectFourEntities> options,
            IHubContext<ConnectFourHub> hubContext)
            : base(logger, options)
        {
            _hubContext = hubContext;
        }

        [NonAction]
        public async Task NotifyMoveCreated(Guid gameId, int row, int column, int playerTurn)
        {
            if (playerTurn == 1) // Human player
            {
                await _hubContext.Clients.All.SendAsync("PlayerMoved", gameId, row, column, playerTurn);
            }
            else // Computer's move
            {
                await _hubContext.Clients.All.SendAsync("ComputerMoved", gameId, row, column);
            }
        }
    }
}