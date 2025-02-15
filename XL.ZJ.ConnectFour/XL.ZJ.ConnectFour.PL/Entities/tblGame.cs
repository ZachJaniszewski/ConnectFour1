using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.PL.Entities
{
    public class tblGame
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



        //

    }
}
