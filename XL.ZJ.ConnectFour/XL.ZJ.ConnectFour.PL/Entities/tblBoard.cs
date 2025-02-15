using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.PL.Entities
{
    public class tblBoard
    {
        public Guid Id { get; set; }

        public Guid GameId { get; set; }

        public int Board_Height { get; set; }

        public int Board_Width { get; set; }

        public string Board_State { get; set; }

    
        //changes

    }
}
