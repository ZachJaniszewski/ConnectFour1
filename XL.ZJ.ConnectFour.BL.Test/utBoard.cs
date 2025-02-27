using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.BL.Test
{
    [TestClass]
    public class utBoard : utBase<tblBoard>
    {
        [TestMethod]
        public async void LoadTest()
        {
            var boards = await new BoardManager(options, logger).LoadAsync();
            Assert.IsNotNull(boards);
        }


        [TestMethod]
        public async void InsertTest()
        {
          
            Board entity = new Board()
            {
                GameId = Guid.NewGuid(),
                Board_Height = 6,
                Board_Width = 7,
                Board_State = "0000000,0000000,0000000,0000000,0000000,0000000"
            };

            Guid results = await new BoardManager(options, logger).InsertAsync(entity, true);
            Assert.AreNotEqual(Guid.Empty, results);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            Board entity = (await new BoardManager(options, logger).LoadAsync()).FirstOrDefault();
            entity.Board_State = "1000000,0000000,0000000,0000000,0000000,0000000";
            Assert.IsTrue(await new BoardManager(options, logger).UpdateAsync(entity, true) > 0);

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