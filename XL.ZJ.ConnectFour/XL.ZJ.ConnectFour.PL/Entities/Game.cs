using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.PL.Entities
{
    public class Game
    {

        public Guid Id { get; set; }

        public Guid Player1Id { get; set; }

        public Guid Player2Id { get; set;}

        public bool IsPlayer1Turn { get; set; } = true;



    }
}
