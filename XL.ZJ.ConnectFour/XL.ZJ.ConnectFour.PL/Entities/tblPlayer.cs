using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.PL.Entities
{
    public class tblPlayer
    {

        public Guid Id { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public int Wins {  get; set; }

        public int Losses { get; set; }

        public int Draw { get; set; }



    }
}
