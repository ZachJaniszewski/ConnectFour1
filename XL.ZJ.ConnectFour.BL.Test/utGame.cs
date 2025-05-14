using XL.ZJ.ConnetFour.Reporting;

namespace XL.ZJ.ConnectFour.BL.Test
{
    [TestClass]
    public class utGame : utBase<tblGame>
    {

        [TestMethod]
        public async Task LoadTest()
        {
            Assert.IsNotNull(await new GameManager(options, logger).LoadAsync());
        }


        [TestMethod]
        public async Task InsertTest()
        {
            
            var playerManager = new PlayerManager(options, logger);
            var players = await playerManager.LoadAsync();
            Assert.IsTrue(players.Any(), "Grab player from database");

           
            Game entity = new Game()
            {
                Player1Id = players.First().Id,  
                Player2Id = players.First().Id,  
                Title = "Test Game",
                GameDate = DateTime.Now,
                Player1_Color = "red",
                Player2_Color = "black",
                GameStatus = "in_progress",
                isWinner = false
            };

            Guid results = await new GameManager(options, logger).InsertAsync(entity, false);
            Assert.AreNotEqual(Guid.Empty, results);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            var gameManager = new GameManager(options, logger);
            Game entity = (await gameManager.LoadAsync()).FirstOrDefault();

            entity.GameStatus = "in_progress";
            await gameManager.UpdateAsync(entity, true);

            entity.GameStatus = "complete";
            int result = await gameManager.UpdateAsync(entity, true);

            Assert.IsTrue(result > 0);

        }

        [TestMethod]
        public async Task DeleteTest()
        {
            Game entity = (await new GameManager(options, logger).LoadAsync()).FirstOrDefault();
            Assert.IsTrue(new GameManager(options, logger).DeleteAsync(entity.Id, true).Result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            Game entity = (await new GameManager(options, logger).LoadAsync()).FirstOrDefault();
            Assert.AreEqual(new GameManager(options, logger).LoadByIdAsync(entity.Id).Result.Id, entity.Id);
        }

        [TestMethod]
        public async Task LoadByPlayerTest()
        {
            Game entity = (await new GameManager(options, logger).LoadAsync()).FirstOrDefault();
            List<Game> playerGames = await new GameManager(options, logger).LoadAsync(entity.Player1Id);
            Assert.IsTrue(playerGames.Count > 0);
        }

    }
}