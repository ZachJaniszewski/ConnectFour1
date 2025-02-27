using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.BL.Test
{
    [TestClass]
    public class utGame : utBase<tblGame>
    {
        [TestMethod]
        public async void LoadTest()
        {
            Assert.IsNotNull(await new GameManager(options, logger).LoadAsync());
        }


        [TestMethod]
        public async void InsertTest()
        {

            Game entity = new Game()
            {
                Player1Id = Guid.NewGuid(),
                Player2Id = Guid.NewGuid(),
                BoardId = Guid.NewGuid(),
                Title = "test",
                GameDate = DateTime.Now,
                Player1_Color = "red",
                Player2_Color = "black",
                GameStatus = "in_progress",
                isWinner = false
            };

            Guid results = await new GameManager(options, logger).InsertAsync(entity, true);
            Assert.AreNotEqual(Guid.Empty, results);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
           Game entity = (await new GameManager(options, logger).LoadAsync()).FirstOrDefault();
            entity.GameStatus = "complete";
            Assert.IsTrue(await new GameManager(options, logger).UpdateAsync(entity, true) > 0);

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