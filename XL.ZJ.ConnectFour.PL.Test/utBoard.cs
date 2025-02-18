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
    public class utBoard : utBase<tblBoard>
    {

        [TestMethod]
        public void LoadTest()
        {
            var list = base.LoadTest();
            Assert.AreEqual(6, list.Count());
        }

        [TestMethod]
        public void InsertTest()
        {
            // Make an entity
            tblBoard entity = new tblBoard
            {
                Id = Guid.NewGuid(),
                GameId = Guid.NewGuid(),
                Board_Height = 6,
                Board_Width = 7,
                Board_State = "Empty"
            };

            int result = base.InsertTest(entity);
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void UpdateTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            if (item != null)
            {
                item.Board_State = "Updated";
                int result = base.UpdateTest(item);
                Assert.IsTrue(result > 0);
            }
        }

        [TestMethod]
        public void DeleteTest()
        {
            var entity = base.LoadTest().FirstOrDefault();
            if (entity != null)
            {
                int result = base.DeleteTest(entity);
                Assert.AreNotEqual(result, 0);
            }
        }

        [TestMethod]
        public void LoadByIdTest()
        {
            var item = base.LoadTest().FirstOrDefault();
            if (item != null)
            {
                tblBoard entity = dc.tblBoards.Where(e => e.Id == item.Id).FirstOrDefault();
                Assert.AreEqual(entity.Id, item.Id);
            }
        }
    }
}


