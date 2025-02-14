using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace XL.ZJ.ConnectFour.PL.Test

{
    [TestClass]
    public abstract class utBase<T> where T : class
    {
        protected ConnectFourEntities dc;
        protected IDbContextTransaction tx;

        private IConfigurationRoot configuration;
        private DbContextOptions<ConnectFourEntities> options;

        public utBase()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

            configuration = builder.Build();

            options = new DbContextOptionsBuilder<ConnectFourEntities>()
                .UseSqlServer(configuration.GetConnectionString("ConnectFourConnection"))
                .Options;

            dc = new ConnectFourEntities(options);
        }

        public List<T> LoadTest()
        {
            return dc.Set<T>().ToList();
        }

        public void LoadTest(int expected)
        {
            Assert.AreEqual(expected, dc.Set<T>().ToList().Count);

        }

        public int InsertTest(T row)
        {
            // Add the row like
            // dc.tblFormats.Add(row);
            dc.Set<T>().Add(row);
            return dc.SaveChanges();
        }

        public int DeleteTest(T row)
        {
            dc.Set<T>().Remove(row);
            return dc.SaveChanges();
        }

        public int UpdateTest(T row)
        {
            // Make the row think that it is modified
            dc.Entry(row).State = EntityState.Modified;
            return dc.SaveChanges();
        }

        [TestInitialize]
        public void Initialize()
        {
            //dc = new DVDCentralEntities();
            tx = dc.Database.BeginTransaction();
        }

        [TestCleanup]
        public void Cleanup()
        {
            tx.Rollback();
            tx.Dispose();
            dc = null;
        }
    }
}

