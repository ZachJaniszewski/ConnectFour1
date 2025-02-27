namespace XL.ZJ.ConnectFour.PL.Entities
{
    public partial class tblBoard : IEntity
    {
        public Guid Id { get; set; }

        public Guid GameId { get; set; }

        public int Board_Height { get; set; }

        public int Board_Width { get; set; }

        public string Board_State { get; set; }

        public virtual tblGame Game { get; set; }

    }
}
