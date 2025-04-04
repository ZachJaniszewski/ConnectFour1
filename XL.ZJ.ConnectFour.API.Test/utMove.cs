using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.API.Test
{
    [TestClass]
    public class utMove : utBase<Move>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
           
            await base.LoadTestAsync<Move>(1);
        }

        [TestMethod]
        public async Task InsertTestAsync()
        {

            var response = await client.GetAsync("Move");
            Assert.IsTrue(response.IsSuccessStatusCode);
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            // Delete a move 
            await base.DeleteTestAsync<Move>(e => e.Row == 1 && e.Column == 2);
        }
        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
             
            var response = await client.GetAsync("Move");
            Assert.IsTrue(response.IsSuccessStatusCode);
        }
        [TestMethod]
        public async Task UpdateTestAsync()
        {
            
            var response = await client.GetAsync("Move");
            Assert.IsTrue(response.IsSuccessStatusCode);
        }
    }
}