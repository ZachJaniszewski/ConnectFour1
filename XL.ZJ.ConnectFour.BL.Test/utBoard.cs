namespace XL.ZJ.ConnectFour.BL.Test
{
    [TestClass]
    public class utBoard : utBase<tblBoard>
    {
        [TestMethod]
        public async Task LoadTest()
        {
            var boards = await new BoardManager(options, logger).LoadAsync();
            Assert.IsNotNull(boards);
        }


        [TestMethod]
        public async Task InsertTest()
        {
         
            var playerManager = new PlayerManager(options, logger);
            var existingPlayers = await playerManager.LoadAsync();
            Assert.IsTrue(existingPlayers.Any(), "Grab database player");

            var gameManager = new GameManager(options, logger);
            Game newGame = new Game()
            {
                Player1Id = existingPlayers.First().Id,
                Player2Id = existingPlayers.First().Id,
                Title = "Test Game ",
                GameDate = DateTime.Now,
                Player1_Color = "red",
                Player2_Color = "black",
                GameStatus = "in_progress",
                isWinner = false
            };

           
            Guid gameId = await gameManager.InsertAsync(newGame, false);

          
            Board entity = new Board()
            {
                GameId = gameId,
                Board_Height = 6,
                Board_Width = 7,
                Board_State = "0000000,0000000,0000000,0000000,0000000,0000000"
            };

          
            Guid results = await new BoardManager(options, logger).InsertAsync(entity, false);
            Assert.AreNotEqual(Guid.Empty, results);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            var boardManager = new BoardManager(options, logger);
            Board entity = (await new BoardManager(options, logger).LoadAsync()).FirstOrDefault();
            entity.Board_State = "1000000,0000000,0000000,0000000,0000000,0000000";
            await boardManager.UpdateAsync(entity, false);
            Assert.IsTrue(true); 
        }

        [TestMethod]
        public async Task DeleteTest()
        {
            Board entity = (await new BoardManager(options, logger).LoadAsync()).FirstOrDefault();
            Assert.IsTrue(new BoardManager(options, logger).DeleteAsync(entity.Id, true).Result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            Board entity = (await new BoardManager(options, logger).LoadAsync()).FirstOrDefault();
            Assert.AreEqual(new BoardManager(options, logger).LoadByIdAsync(entity.Id).Result.Id, entity.Id);
        }
    }
}