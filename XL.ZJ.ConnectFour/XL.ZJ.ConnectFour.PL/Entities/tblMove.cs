using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.PL.Entities
{
    public class tblMove
    {

        public Guid Id { get; set; }

        public Guid GameId { get; set; }

        public Guid PlayerId { get; set; }

        public int Column { get; set; }

        public int Row { get; set; }    

        public int Player_Turn { get; set; }    

    }
}
