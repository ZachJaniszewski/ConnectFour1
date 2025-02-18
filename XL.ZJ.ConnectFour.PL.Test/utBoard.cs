using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using XL.ZJ.ConnectFour.PL.Data;
using XL.ZJ.ConnectFour.PL.Entities;

namespace XL.ZJ.ConnectFour.PL.Test
{
    [TestClass]
    public class utBoard : utBase<tblBoard>
    {

        [TestMethod]
        public void LoadTest()
        {
            var list = base.LoadTest();
            Assert.AreEqual(2, list.Count());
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

            tblGame game = new tblGame();
            game.Id = Guid.NewGuid();
            game.Player1Id = player.Id;
            game.Player2Id = player.Id;
            game.Title = "test";
            game.GameDate = DateTime.Now;
            game.GameStatus = "in progress";  
            game.Player1_Color = "red";      
            game.Player2_Color = "blue";
            dc.tblGames.Add(game);
            dc.SaveChanges();

            tblBoard entity = new tblBoard();
            entity.Id = Guid.NewGuid();
            entity.GameId = game.Id;  
            entity.Board_State = "Empty";

            dc.tblBoards.Add(entity);
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            if (item != null)
            {
                item.Board_State = "Updated";
                int result = base.UpdateTest(item);
                Assert.IsTrue(result > 0);
            }
        }

        [TestMethod]
        public void DeleteTest()
        {
            var entity = base.LoadTest().FirstOrDefault();
            if (entity != null)
            {
                int result = base.DeleteTest(entity);
                Assert.AreNotEqual(result, 0);
            }
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            if (item != null)
            {
                tblBoard entity = dc.tblBoards.Where(e => e.Id == item.Id).FirstOrDefault();
                Assert.AreEqual(entity.Id, item.Id);
            }
        }
    }
}


