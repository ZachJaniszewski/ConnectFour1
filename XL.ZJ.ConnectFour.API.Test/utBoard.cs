using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using XL.ZJ.ConnectFour.BL;
using XL.ZJ.ConnectFour.PL;
using XL.ZJ.ConnectFour.PL.Data;


namespace XL.ZJ.ConnectFour.API.Test
{
    [TestClass]
    public class utBoard : utBase<Board>
    {

        [TestMethod]
        public async Task LoadTestAsync()
        {
         
            await base.LoadTestAsync<Board>(1);
        }

        [TestMethod]
        public async Task InsertTestAsync()
        {
           
            var response = await client.GetAsync("Board");
            Assert.IsTrue(response.IsSuccessStatusCode);
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            // Delete a board 
            await base.DeleteTestAsync<Board>(e => e.Board_State.Contains("0000000"));
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            // Load a board 
            await base.LoadByIdTestAsync<Board>(e => e.Board_State.Contains("0000000"));
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
            var response = await client.GetAsync("Board");
            Assert.IsTrue(response.IsSuccessStatusCode);
        }
    }
}