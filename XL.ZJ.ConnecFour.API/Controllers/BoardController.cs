namespace XL.ZJ.ConnecFour.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BoardController : GenericController<Board, BoardManager, ConnectFourEntities>
    {
        public BoardController(ILogger<BoardController> logger, DbContextOptions<ConnectFourEntities> options) : base(logger, options)
        {
        }
    }
}
