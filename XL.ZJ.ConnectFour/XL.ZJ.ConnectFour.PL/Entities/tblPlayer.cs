namespace XL.ZJ.ConnectFour.PL.Entities
{
    public partial class tblPlayer
    {

        public Guid Id { get; set; }

        public string playerName { get; set; }

        public string Password { get; set; }

        public int Wins {  get; set; }

        public int Losses { get; set; }

        public int Draw { get; set; }

        public virtual ICollection<tblGame> Games { get; set; }
        public virtual ICollection<tblMove> Moves { get; set; }

    }
}
