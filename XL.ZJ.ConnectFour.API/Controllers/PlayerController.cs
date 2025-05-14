using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using XL.ZJ.ConnectFour.API.Models;
namespace XL.ZJ.ConnectFour.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayerController : GenericController<Player, PlayerManager, ConnectFourEntities>
    {
        private readonly IPlayerService _playerService;
        public PlayerController(
            IPlayerService playerService,
            ILogger<PlayerController> logger,
            DbContextOptions<ConnectFourEntities> options) : base(logger, options)
        {
            _playerService = playerService;
        }

        [AllowAnonymous]
        [HttpPost("authenticate")]
        public IActionResult Authenticate(AuthenticateRequest model)
        {
            var response = _playerService.Authenticate(model);
            if (response == null)
            {
                logger.LogWarning("Authentication unsuccessful for {UserName}", model.UserName);
                return BadRequest(new { message = "Username or password is incorrect" });
            }
            logger.LogWarning("Authentication successful for {UserName}", model.UserName);
            return Ok(response);
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var players = _playerService.GetAll();
            return Ok(players);
        }
     
    }
}