using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.BL.Test
{
    [TestClass]
    public class utMove : utBase<tblMove>
    {
        [TestMethod]
        public async void LoadTest()
        {
            Assert.IsNotNull(await new MoveManager(options, logger).LoadAsync());
        }


        [TestMethod]
        public async void InsertTest()
        {

            Move entity = new Move()
            {
                GameId = Guid.NewGuid(),
                PlayerId = Guid.NewGuid(),
                Column = 2,
                Row = 1,
                PlayerTurn = 1
            };

            Guid results = await new MoveManager(options, logger).InsertAsync(entity, true);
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