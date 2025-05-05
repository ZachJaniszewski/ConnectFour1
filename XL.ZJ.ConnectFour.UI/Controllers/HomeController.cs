using Microsoft.AspNetCore.Mvc;
using XL.ZJ.ConnectFour.PL.Data;
using XL.ZJ.ConnectFour.PL.Entities;


namespace XL.ZJ.ConnectFour.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ConnectFourEntities _context;

        public HomeController(ILogger<HomeController> logger, ConnectFourEntities context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Signup()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Hash the password 
            string hashedPassword = GetHash(password);

            // Look up the player in the database
            var player = _context.tblPlayers.FirstOrDefault(p =>
                p.UserName == username && p.Password == hashedPassword);

            if (player == null)
            {
                // Make sure the login in valid
                ViewBag.ErrorMessage = "Invalid Username or Password!";
                return View("Index");
            }

            // Store player's info in session
            HttpContext.Session.SetString("PlayerId", player.Id.ToString());
            HttpContext.Session.SetString("PlayerName", player.UserName);

            // Redirect to player stats
            return RedirectToAction("PlayerStats", "Player");
        }

        [HttpPost]
        public IActionResult Register(string username, string password)
        {
            // Check if username already exists first
            if (_context.tblPlayers.Any(p => p.UserName == username))
            {
                ViewBag.ErrorMessage = "Username already exists";
                return View("Signup");
            }

            // Create a new player
            var player = new tblPlayer
            {
                Id = Guid.NewGuid(),
                UserName = username,
                Password = GetHash(password), 
                Wins = 0,
                Losses = 0,
                Draws = 0
            };

            // Save the new player to the database
            _context.tblPlayers.Add(player);
            _context.SaveChanges();

            // Store their information in session
            HttpContext.Session.SetString("PlayerId", player.Id.ToString());
            HttpContext.Session.SetString("PlayerName", player.UserName);

            // Redirect to player stats
            return RedirectToAction("PlayerStats", "Player");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

    
        // GetHash method for password. 
        private static string GetHash(string Password)
        {
            using (var hasher = new System.Security.Cryptography.SHA1Managed())
            {
                var hashbytes = System.Text.Encoding.UTF8.GetBytes(Password);
                return Convert.ToBase64String(hasher.ComputeHash(hashbytes));
            }
        }
    }
}