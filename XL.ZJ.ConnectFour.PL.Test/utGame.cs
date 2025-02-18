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
    public class utGame : utBase<tblGame>
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.IsTrue(dc.tblGames.Count() >= 0);
        }

        [TestMethod]
        public void InsertTest()
        {
            tblPlayer player = new tblPlayer();
            player.Id = Guid.NewGuid();
            player.UserName = "tester";
            player.Password = "password";
            dc.tblPlayers.Add(player);
            dc.SaveChanges();

            tblGame entity = new tblGame();
            entity.Id = Guid.NewGuid();
            entity.Player1Id = player.Id;  
            entity.Player2Id = player.Id;
            entity.Title = "test";
            entity.GameDate = DateTime.Now;
            entity.Player1_Color = "red";
            entity.Player2_Color = "blue";
            entity.GameStatus = "in progress";
            entity.isWinner = false;

            dc.tblGames.Add(entity);
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblGame entity = dc.tblGames.FirstOrDefault();
            if (entity != null)
            {
                entity.GameStatus = "Finished";
                int result = dc.SaveChanges();
                Assert.IsTrue(result > 0);
            }
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblGame entity = dc.tblGames.FirstOrDefault();
            if (entity != null)
            {
                dc.tblGames.Remove(entity);
                int result = dc.SaveChanges();
                Assert.AreNotEqual(result, 0);
            }
        }

        [TestMethod]
        public void LoadIdTest()
        {
            var testId = dc.tblGames.FirstOrDefault()?.Id;
            if (testId != null)
            {
                tblGame entity = dc.tblGames.Where(e => e.Id == testId).FirstOrDefault();
                Assert.AreEqual(entity.Id, testId);
            }
        }
    }
}
