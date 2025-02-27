namespace XL.ZJ.ConnectFour.PL.Entities
{
    public partial class tblPlayer : IEntity
    {

        public Guid Id { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public int Wins {  get; set; }

        public int Losses { get; set; }

        public int Draws { get; set; }

    }
}
