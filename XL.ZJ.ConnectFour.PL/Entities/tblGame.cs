namespace XL.ZJ.ConnectFour.PL.Entities
{
    public partial class tblGame : IEntity
    {

        public Guid Id { get; set; }

        public Guid Player1Id { get; set; }

        public Guid Player2Id { get; set;}

        public Guid BoardId { get; set; }

        public string Title { get; set; }

        public DateTime GameDate { get; set; }

        public string Player1_Color { get; set; }

        public string Player2_Color { get; set; }

        public string GameStatus { get; set; }

        public bool isWinner {  get; set; }

        public virtual tblPlayer Player1 { get; set; }
        public virtual tblPlayer Player2 { get; set; }
        public virtual tblBoard Board { get; set; }
        public virtual ICollection<tblMove> Moves { get; set; }

    }
}
