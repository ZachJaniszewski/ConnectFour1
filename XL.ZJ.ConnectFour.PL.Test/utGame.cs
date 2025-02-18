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
            //Make an entity
            tblGame entity = new tblGame();
            entity.Id = Guid.NewGuid();
            entity.Player1Id = Guid.NewGuid();
            entity.Player2Id = Guid.NewGuid();
            entity.BoardId = Guid.NewGuid();
            entity.Title = "test";
            entity.GameDate = DateTime.Now;
            entity.Player1_Color = "Red";
            entity.Player2_Color = "Yellow";
            entity.GameStatus = "In Progress";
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
