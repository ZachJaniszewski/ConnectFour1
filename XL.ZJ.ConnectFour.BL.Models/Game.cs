using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace XL.ZJ.ConnectFour.BL.Models
{
    public class Game
    {
        public Guid Id { get; set; }

        public Guid Player1Id { get; set; }

        public Guid Player2Id { get; set; }

        public Guid BoardId { get; set; }

        [DisplayName("Game Title")]
        public string Title { get; set; }

        [DisplayName("Game Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm:ss}")]
        public DateTime GameDate { get; set; }

        [DisplayName("Player 1 Color")]
        public string Player1_Color { get; set; }

        [DisplayName("Player 2 Color")]
        public string Player2_Color { get; set; }

        [DisplayName("Game Status")]
        public string GameStatus { get; set; }

        [DisplayName("Winner")]
        public bool isWinner { get; set; }

        [DisplayName("Player 1")]
        public string Player1Name { get; set; }

        [DisplayName("Player 2")]
        public string Player2Name { get; set; }

        [DisplayName("Current Player")]
        public int CurrentPlayer {  get; set; }  

    }
}
