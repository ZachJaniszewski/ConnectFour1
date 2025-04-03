namespace XL.ZJ.ConnectFour.API.Services;

using XL.ZJ.ConnectFour.API.Helpers;
using XL.ZJ.ConnectFour.PL.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using XL.ZJ.ConnectFour.API.Models;
using XL.ZJ.ConnectFour.BL;
using XL.ZJ.ConnectFour.BL.Models;

public interface IPlayerService
{
    AuthenticateResponse Authenticate(AuthenticateRequest model);
    Task<IEnumerable<Player>> GetAll();
    Task<Player> GetById(Guid id);
}

public class PlayerService : IPlayerService
{
    List<Player> _players;
    private readonly AppSettings _appSettings;
    private readonly DbContextOptions<ConnectFourEntities> dbOptions;
    private readonly ILogger<PlayerService> _logger;

    public PlayerService(
        IOptions<AppSettings> appSettings,
        DbContextOptions<ConnectFourEntities> options,
        ILogger<PlayerService> logger)
    {
        _appSettings = appSettings.Value;
        dbOptions = options;
        _logger = logger;
    }

    public AuthenticateResponse Authenticate(AuthenticateRequest model)
    {
        var player = new PlayerManager(dbOptions, _logger)
                        .LoadAsync()
                        .Result
                        .SingleOrDefault(x => x.UserName == model.UserName
                                        && x.Password == PlayerManager.GetHash(model.Password));

        // return null if player not found
        if (player == null) return null;

        // authentication successful so generate jwt token
        var token = generateJwtToken(player);
        return new AuthenticateResponse(player, token);
    }

    public async Task<IEnumerable<Player>> GetAll()
    {
        _players = await new PlayerManager(dbOptions, _logger).LoadAsync();
        return _players;
    }

    public async Task<Player> GetById(Guid id)
    {
        return (await new PlayerManager(dbOptions, _logger).LoadAsync())
            .FirstOrDefault(x => x.Id == id);
    }

    // helper methods
    private string generateJwtToken(Player player)
    {
        // generate token that is valid for 7 days
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_appSettings.Secret);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[] { new Claim("id", player.Id.ToString()) }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}