using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;
using XL.ZJ.ConnectFour.PL.Data;
using XL.ZJ.ConnectFour.PL.Entities;
namespace XL.ZJ.ConnectFour.PL.Test
{
    [TestClass]
    public class utBoard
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

            Assert.IsTrue(dc.tblBoards.Count() >= 0);
        }

        [TestMethod]

        public void InsertTest()
        {

            //Make an entity
            tblBoard entity = new tblBoard();
            entity.Id = Guid.NewGuid();
            entity.GameId = Guid.NewGuid();
            entity.Board_Height = 6;
            entity.Board_Width = 7;
            entity.Board_State = "Empty";


            //Add the entity to the database
            dc.tblBoards.Add(entity);

            //Commit the changes
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);

        }

        [TestMethod]

        public void UpdateTest()
        {

            tblBoard entity = dc.tblBoards.FirstOrDefault();
            if (entity != null) 
            {
                entity.Board_State = "Updated";
                int result = dc.SaveChanges();
                Assert.IsTrue (result > 0);
            
            }


        }

        [TestMethod]
        public void DeleteTest()
        {

            tblBoard entity = dc.tblBoards.FirstOrDefault();
            if (entity != null)
            {

                dc.tblBoards.Remove(entity);
                int result = dc.SaveChanges();
                Assert.AreNotEqual(result, 0);
            }

            

        }

        [TestMethod]
        public void LoadIdTest()
        {
            var testId = dc.tblBoards.FirstOrDefault()?.Id; 
            if (testId != null)
            {
                tblBoard entity = dc.tblBoards.Where(e => e.Id == testId).FirstOrDefault();
                Assert.AreEqual(entity.Id, testId);
            }
        }
    }
}


