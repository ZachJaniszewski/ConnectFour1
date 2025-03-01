namespace XL.ZJ.ConnectFour.PL.Test
{
    [TestClass]
    public class utMove : utBase<tblMove>
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.IsTrue(dc.tblMoves.Count() >= 0);
        }

        [TestMethod]
        public void InsertTest()
        {
            //Make an entity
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
            game.isWinner = false;
            dc.tblGames.Add(game);
            dc.SaveChanges();

            tblMove entity = new tblMove();
            entity.Id = Guid.NewGuid();
            entity.GameId = game.Id;  
            entity.Column = 1;
            entity.Row = 1;
            entity.PlayerId = player.Id;

            dc.tblMoves.Add(entity);
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblMove entity = dc.tblMoves.FirstOrDefault();
            if (entity != null)
            {
                int originalColumn = entity.Column;
                entity.Column = originalColumn == 1 ? 2 : 1;
                int result = dc.SaveChanges();
                Assert.AreEqual(1, result, "Update should affect exactly one row");

         
                tblMove updatedEntity = dc.tblMoves.FirstOrDefault(m => m.Id == entity.Id);
                Assert.AreNotEqual(originalColumn, updatedEntity.Column, "Column should have changed");
            }
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblMove entity = dc.tblMoves.FirstOrDefault();
            if (entity != null)
            {
                dc.tblMoves.Remove(entity);
                int result = dc.SaveChanges();
                Assert.AreNotEqual(result, 0);
            }
        }

        [TestMethod]
        public void LoadIdTest()
        {
            var testId = dc.tblMoves.FirstOrDefault()?.Id;
            if (testId != null)
            {
                tblMove entity = dc.tblMoves.Where(e => e.Id == testId).FirstOrDefault();
                Assert.AreEqual(entity.Id, testId);
            }
        }
    }
}