namespace XL.ZJ.ConnecFour.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoveController : GenericController<Move, MoveManager, ConnectFourEntities>
    {
        public MoveController(ILogger<MoveController> logger, DbContextOptions<ConnectFourEntities> options) : base(logger, options)
        {
        }
    }
}
