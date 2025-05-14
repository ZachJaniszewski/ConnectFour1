using XL.ZJ.ConnetFour.Reporting;

namespace XL.ZJ.ConnectFour.BL.Test
{
    [TestClass]
    public class utPlayer : utBase<tblPlayer>
    {

        [TestMethod]
        public async Task ExportDataTest()
        {
            List<Player> entities = await new PlayerManager(options, logger).LoadAsync();
            string[] columns = new string[] { "Id", "UserName", "Password", "Wins", "Losses", "Draws" };
            var data = PlayerManager.ConvertData(entities, columns);
            Excel.Export("player.xlsx", data);
        }

        [TestMethod]
        public async Task LoadTest()
        {
            Assert.IsNotNull(await new PlayerManager(options, logger).LoadAsync());
        }


        [TestMethod]
        public async Task InsertTest()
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
            var playerManager = new PlayerManager(options, logger);
            var entity = (await playerManager.LoadAsync()).FirstOrDefault();

            entity.Losses = 1;
            await playerManager.UpdateAsync(entity, false);
        }




        [TestMethod]
        public async Task DeleteTest()
        {
            var playerManager = new PlayerManager(options, logger);
            Player entity = new Player()
            {
                UserName = "delete_test_user",
                Password = "delete_test_password",
                Wins = 0,
                Losses = 0,
                Draws = 0
            };

            Guid newPlayerId = await playerManager.InsertAsync(entity, false);
            Assert.AreNotEqual(Guid.Empty, newPlayerId);

            Assert.IsTrue(await playerManager.DeleteAsync(newPlayerId, false) > 0);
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
       
            Assert.IsTrue(await new PlayerManager(options, logger).Login(new Player { UserName = "Xue", Password = "maple" }));
            Assert.IsTrue(await new PlayerManager(options, logger).Login(new Player { UserName = "Zachary", Password = "maple" }));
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
