namespace XL.ZJ.ConnectFour.API.Models
{
    public class AuthenticateResponse
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Draws { get; set; }
        public string PlayerStats { get; set; }
        public string Token { get; set; }

        public AuthenticateResponse(XL.ZJ.ConnectFour.BL.Models.Player player, string token)
        {
            Id = player.Id;
            UserName = player.UserName;
            Wins = player.Wins;
            Losses = player.Losses;
            Draws = player.Draws;
            PlayerStats = player.PlayerStats;
            Token = token;
        }
    }
}
