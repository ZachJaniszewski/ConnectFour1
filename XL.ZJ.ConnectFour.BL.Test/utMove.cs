namespace XL.ZJ.ConnectFour.BL.Test
{
    [TestClass]
    public class utMove : utBase<tblMove>
    {
        [TestMethod]
        public async Task LoadTest()
        {
            Assert.IsNotNull(await new MoveManager(options, logger).LoadAsync());
        }


        [TestMethod]
        public async Task InsertTest()
        {
            
            var gameManager = new GameManager(options, logger);
            var games = await gameManager.LoadAsync();
            Assert.IsTrue(games.Any(), "Grab a game from the database");

           
            Move entity = new Move()
            {
                GameId = games.First().Id,  
                PlayerId = games.First().Player1Id,  
                Column = 2,
                Row = 1,
                PlayerTurn = 1
            };

            Guid results = await new MoveManager(options, logger).InsertAsync(entity, false);
            Assert.AreNotEqual(Guid.Empty, results);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            Move entity = (await new MoveManager(options, logger).LoadAsync()).FirstOrDefault();
            entity.PlayerTurn = 2;
            Assert.IsTrue(await new MoveManager(options, logger).UpdateAsync(entity, true) > 0);

        }

        [TestMethod]
        public async Task DeleteTest()
        {
            Move entity = (await new MoveManager(options, logger).LoadAsync()).FirstOrDefault();
            Assert.IsTrue(new MoveManager(options, logger).DeleteAsync(entity.Id, true).Result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            Move entity = (await new MoveManager(options, logger).LoadAsync()).FirstOrDefault();
            Assert.AreEqual(new MoveManager(options, logger).LoadByIdAsync(entity.Id).Result.Id, entity.Id);
        }

        [TestMethod]
        public async Task LoadByGameTest()
        {
            Move entity = (await new MoveManager(options, logger).LoadAsync()).FirstOrDefault();
            List<Move> gameMoves = await new MoveManager(options, logger).LoadAsync(entity.GameId);
            Assert.IsTrue(gameMoves.Count > 0);
        }
    }
}