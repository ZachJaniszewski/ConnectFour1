namespace XL.ZJ.ConnectFour.PL.Entities
{
    public partial class tblMove
    {

        public Guid Id { get; set; }

        public Guid GameId { get; set; }

        public Guid PlayerId { get; set; }

        public int Column { get; set; }

        public int Row { get; set; }    

        public int Player_Turn { get; set; }

        public virtual ICollection<tblGame> Games { get; set; }
        public virtual ICollection<tblPlayer> Players { get; set; }
    }
}
