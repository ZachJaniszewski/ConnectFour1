using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.PL.Test
{
    [TestClass]
    public class utPlayer
    {
        protected ConnectFourEntities dc;
        protected IDbContextTransaction transaction;

        [TestInitialize]
        public void Initialize()
        {
            dc = new ConnectFourEntities();
            transaction = dc.Database.BeginTransaction();
        }

        [TestCleanup]
        public void Cleanup()
        {
            transaction.Rollback();
            transaction.Dispose();
            dc = null;
        }

        [TestMethod]
        public void LoadTest()
        {

            Assert.IsTrue(dc.tblPlayers.Count() >= 0);
        }

        [TestMethod]

        public void InsertTest()
        {

            //Make an entity
            tblPlayer entity = new tblPlayer();
            entity.Id = Guid.NewGuid();
            entity.UserName = "Test";
            entity.Password = "Password";
            entity.Wins = 0;
            entity.Losses = 0;
            entity.Draws = 0;

            

            //Add the entity to the database
            dc.tblPlayers.Add(entity);

            //Commit the changes
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);

        }

        [TestMethod]

        public void UpdateTest()
        {

            tblPlayer entity = dc.tblPlayers.FirstOrDefault();
            if (entity != null)
            {
                entity.Losses = 1;
                int result = dc.SaveChanges();
                Assert.IsTrue(result > 0);

            }


        }

        [TestMethod]
        public void DeleteTest()
        {

            tblPlayer entity = dc.tblPlayers.FirstOrDefault();
            if (entity != null)
            {

                dc.tblPlayers.Remove(entity);
                int result = dc.SaveChanges();
                Assert.AreNotEqual(result, 0);
            }



        }

        [TestMethod]
        public void LoadIdTest()
        {
            var testId = dc.tblPlayers.FirstOrDefault()?.Id;
            if (testId != null)
            {
                tblPlayer entity = dc.tblPlayers.Where(e => e.Id == testId).FirstOrDefault();
                Assert.AreEqual(entity.Id, testId);
            }
        }
    }
}