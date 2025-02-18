using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.PL.Test
{
    [TestClass]
    public class utMove : utBase<tblMove>
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.IsTrue(dc.tblMoves.Count() >= 0);
        }

        [TestMethod]
        public void InsertTest()
        {
            //Make an entity
            tblMove entity = new tblMove();
            entity.Id = Guid.NewGuid();
            entity.GameId = Guid.NewGuid();
            entity.PlayerId = Guid.NewGuid();
            entity.Column = 1;
            entity.Row = 2;
            entity.Player_Turn = 1;
            dc.tblMoves.Add(entity);
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            tblMove entity = dc.tblMoves.FirstOrDefault();
            if (entity != null)
            {
                entity.Column = 3;
                int result = dc.SaveChanges();
                Assert.IsTrue(result > 0);
            }
        }

        [TestMethod]
        public void DeleteTest()
        {
            tblMove entity = dc.tblMoves.FirstOrDefault();
            if (entity != null)
            {
                dc.tblMoves.Remove(entity);
                int result = dc.SaveChanges();
                Assert.AreNotEqual(result, 0);
            }
        }

        [TestMethod]
        public void LoadIdTest()
        {
            var testId = dc.tblMoves.FirstOrDefault()?.Id;
            if (testId != null)
            {
                tblMove entity = dc.tblMoves.Where(e => e.Id == testId).FirstOrDefault();
                Assert.AreEqual(entity.Id, testId);
            }
        }
    }
}