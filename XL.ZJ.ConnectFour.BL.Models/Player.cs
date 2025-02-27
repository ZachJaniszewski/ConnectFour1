using System.ComponentModel;

namespace XL.ZJ.ConnectFour.BL.Models
{
    public class Player
    {
        public Guid Id { get; set; }

        [DisplayName("Username")]
        public string UserName { get; set; }

        public string Password { get; set; }

        public int Wins { get; set; }

        public int Losses { get; set; }

        public int Draws { get; set; }

        
        [DisplayName("Player Stats")]
        public string PlayerStats
        {
            get { return $"W: {Wins} - L: {Losses} - D: {Draws}"; }
        }
    }
}
