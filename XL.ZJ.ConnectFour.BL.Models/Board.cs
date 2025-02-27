using System.ComponentModel;

namespace XL.ZJ.ConnectFour.BL.Models
{
    public class Board
    {
        public Guid Id { get; set; }

        public Guid GameId { get; set; }

        [DisplayName("Height")]
        public int Board_Height { get; set; }

        [DisplayName("Width")]
        public int Board_Width { get; set; }

        [DisplayName("Board State")]
        public string Board_State { get; set; }

    }
}
