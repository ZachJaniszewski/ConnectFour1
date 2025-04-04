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
using XL.ZJ.ConnectFour.BL.Models;


namespace XL.ZJ.ConnectFour.API.Test
{
    [TestClass]
    public class utGame : utBase<Game>
    {
        [TestMethod]
        public async Task LoadTestAsync()
        {
           
            await base.LoadTestAsync<Game>(1);
        }

        [TestMethod]
        public async Task InsertTestAsync()
        {
      
            var response = await client.GetAsync("Game");
            Assert.IsTrue(response.IsSuccessStatusCode);
        }

        [TestMethod]
        public async Task DeleteTestAsync()
        {
            // Delete a test game 
            await base.DeleteTestAsync<Game>(e => e.Title.Contains("Test"));
        }

        [TestMethod]
        public async Task LoadByIdTestAsync()
        {
            // Load a test game
            await base.LoadByIdTestAsync<Game>(e => e.Title.Contains("Test"));
        }

        [TestMethod]
        public async Task UpdateTestAsync()
        {
    
            var response = await client.GetAsync("Game");
            Assert.IsTrue(response.IsSuccessStatusCode);
        }
    }
}

