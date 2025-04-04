namespace XL.ZJ.ConnecFour.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : GenericController<Game, GameManager, ConnectFourEntities>
    {
        public GameController(ILogger<GameController> logger, DbContextOptions<ConnectFourEntities> options) : base(logger, options)
        {
        }
    }
}
