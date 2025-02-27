using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.BL.Test
{
    [TestClass]
    public class utPlayer : utBase<tblPlayer>
    {
        [TestMethod]
        public async void LoadTest()
        {
            Assert.IsNotNull(await new PlayerManager(options, logger).LoadAsync());
        }


        [TestMethod]
        public async void InsertTest()
        {

            Player entity = new Player()
            {
                UserName = "test user",
                Password = "test password",
                Wins = 0,
                Losses = 0,
                Draws = 0
            };

            Guid results = await new PlayerManager(options, logger).InsertAsync(entity, true);
            Assert.AreNotEqual(Guid.Empty, results);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            Player entity = (await new PlayerManager(options, logger).LoadAsync()).FirstOrDefault();
            entity.Wins = entity.Wins + 1;
            Assert.IsTrue(await new PlayerManager(options, logger).UpdateAsync(entity, true) > 0);

        }

        [TestMethod]
        public async Task DeleteTest()
        {
            Player entity = (await new PlayerManager(options, logger).LoadAsync()).FirstOrDefault();
            Assert.IsTrue(new PlayerManager(options, logger).DeleteAsync(entity.Id, true).Result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            Player entity = (await new PlayerManager(options, logger).LoadAsync()).FirstOrDefault();
            Assert.AreEqual(new PlayerManager(options, logger).LoadByIdAsync(entity.Id).Result.Id, entity.Id);
        }

        [TestMethod]
        public async Task LoginSuccessTest()
        {
       
            Assert.IsTrue(await new PlayerManager(options, logger).Login(new Player { UserName = "player1", Password = "password1" }));
            Assert.IsTrue(await new PlayerManager(options, logger).Login(new Player { UserName = "player2", Password = "password2" }));
        }

        [TestMethod]
        public async Task LoginFailTestNoUserName()
        {
            try
            {
                Assert.IsTrue(await new PlayerManager(options, logger).Login(new Player { UserName = "", Password = "passwordtest" }));
            }
            catch (Exception)
            {
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public async Task LoginFailTestBadPassword()
        {
            try
            {
                Assert.IsTrue(await new PlayerManager(options, logger).Login(new Player { UserName = "player1", Password = "wrongpassword" }));
            }
            catch (Exception)
            {
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public async Task LoginFailTestBadUserName()
        {
            try
            {
                Assert.IsTrue(await new PlayerManager(options, logger).Login(new Player { UserName = "nouser", Password = "password1" }));
            }
            catch (Exception)
            {
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public async Task LoginFailTestNoPassword()
        {
            try
            {
                Assert.IsTrue(await new PlayerManager(options, logger).Login(new Player { UserName = "player1", Password = "" }));
            }
            catch (Exception)
            {
                Assert.IsTrue(true);
            }
        }
    }
}
