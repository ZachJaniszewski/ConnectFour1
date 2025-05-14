using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using XL.ZJ.ConnectFour.PL.Data;
using XL.ZJ.ConnectFour.PL.Entities;
using System.Linq;

namespace XL.ZJ.ConnectFour.UI.Controllers
{
    public class GameController : Controller
    {
        private readonly ConnectFourEntities _context;
        private readonly ILogger<GameController> _logger;

        public GameController(ConnectFourEntities context, ILogger<GameController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Game/ConnectFour
        public IActionResult ConnectFour()
        {
            try
            {
                // Get the player ID from session
                string playerIdString = HttpContext.Session.GetString("PlayerId");
                _logger.LogInformation($"Session Player ID: {playerIdString}");

                // Check if player ID exists and is valid
                if (!string.IsNullOrEmpty(playerIdString) && Guid.TryParse(playerIdString, out Guid playerId))
                {
                    // Get player from database to ensure we have latest stats
                    var player = _context.tblPlayers.Find(playerId);

                    if (player != null)
                    {
                        _logger.LogInformation($"Player found: {player.UserName}, W:{player.Wins}, L:{player.Losses}, D:{player.Draws}");
                        return View(player);
                    }
                    else
                    {
                        _logger.LogWarning($"Player with ID {playerId} not found in database");
                    }
                }
                else
                {
                    _logger.LogWarning("No valid player ID in session");
                }

                // If no valid player found, create a temporary guest player
                var guestPlayer = new tblPlayer
                {
                    Id = Guid.Empty,
                    UserName = "Guest",
                    Wins = 0,
                    Losses = 0,
                    Draws = 0
                };

                _logger.LogInformation("Using guest player - no authenticated player found");
                return View(guestPlayer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ConnectFour action");

                // Return a basic player model to avoid crashing
                return View(new tblPlayer
                {
                    Id = Guid.Empty,
                    UserName = "Guest",
                    Wins = 0,
                    Losses = 0,
                    Draws = 0
                });
            }
        }
    }
}
