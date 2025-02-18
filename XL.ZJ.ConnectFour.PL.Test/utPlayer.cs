using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.PL.Test
{
    [TestClass]
    public class utPlayer : utBase<tblPlayer>

    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.IsTrue(dc.tblPlayers.Count() >= 0);
        }

        [TestMethod]
        public void InsertTest()
        {
            //Make an entity
            tblPlayer entity = new tblPlayer();
            entity.Id = Guid.NewGuid();
            entity.UserName = "test";
            entity.Password = "password";
            entity.Wins = 0;
            entity.Losses = 0;
            entity.Draws = 0;
            dc.tblPlayers.Add(entity);
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblPlayer entity = dc.tblPlayers.FirstOrDefault();
            if (entity != null)
            {
                entity.Losses = 2;
                int result = dc.SaveChanges();
                Assert.IsTrue(result > 0);
            }
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblPlayer player = dc.tblPlayers.FirstOrDefault();
            if (player != null)
            {
             
                var games = dc.tblGames.Where(g => g.Player1Id == player.Id || g.Player2Id == player.Id);
                dc.tblGames.RemoveRange(games);
                dc.SaveChanges();

              
                dc.tblPlayers.Remove(player);
                int result = dc.SaveChanges();
                Assert.AreNotEqual(result, 0);
            }
        }

        [TestMethod]
        public void LoadIdTest()
        {
            var testId = dc.tblPlayers.FirstOrDefault()?.Id;
            if (testId != null)
            {
                tblPlayer entity = dc.tblPlayers.Where(e => e.Id == testId).FirstOrDefault();
                Assert.AreEqual(entity.Id, testId);
            }
        }
    }

}