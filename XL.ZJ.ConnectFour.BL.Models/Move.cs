using System.ComponentModel;

namespace XL.ZJ.ConnectFour.BL.Models
{
    public class Move
    {
        public Guid Id { get; set; }
        public Guid GameId { get; set; }
        public Guid PlayerId { get; set; }

        [DisplayName("Column")]
        public int Column { get; set; }

        [DisplayName("Row")]
        public int Row { get; set; }

        [DisplayName("Player Turn")]
        public int PlayerTurn { get; set; }

        [DisplayName("Player Name")]
        public string PlayerName { get; set; }
    }
}
