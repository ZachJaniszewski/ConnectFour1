using Microsoft.AspNetCore.Mvc;
using XL.ZJ.ConnectFour.PL.Data;
using XL.ZJ.ConnectFour.PL.Entities;
using System;

namespace XL.ZJ.ConnectFour.UI.Controllers
{
    public class PlayerController : Controller
    {
        private readonly ConnectFourEntities _context;

        public PlayerController(ConnectFourEntities context)
        {
            _context = context;
        }

        public IActionResult PlayerStats()
        {
            // Grab the player's id from session
            string playerIdString = HttpContext.Session.GetString("PlayerId");

            if (string.IsNullOrEmpty(playerIdString))
            {

                return RedirectToAction("Index", "Home");
            }

            Guid playerId = Guid.Parse(playerIdString);

            // Dind the player in the database
            var player = _context.tblPlayers.Find(playerId);

            if (player == null)
            {

                string playerName = HttpContext.Session.GetString("PlayerName") ?? "Player";

                player = new tblPlayer
                {
                    Id = playerId,
                    UserName = playerName,
                    Wins = 0,
                    Losses = 0,
                    Draws = 0
                };
            }

            // Display the player stats page
            return View(player);
        }

    }
}
