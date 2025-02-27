using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XL.ZJ.ConnectFour.BL.Test
{
    [TestClass]
    public abstract class utBase<T> where T : class
    {
        protected ConnectFourEntities dc;
        protected IDbContextTransaction tx;

        private IConfigurationRoot configuration;
        protected DbContextOptions<ConnectFourEntities> options;
        protected readonly ILogger logger;


        public utBase()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

            configuration = builder.Build();

            options = new DbContextOptionsBuilder<ConnectFourEntities>()
                .UseSqlServer(configuration.GetConnectionString("ConnectFourConnection"))
                .UseLazyLoadingProxies()
                .Options;

            dc = new ConnectFourEntities(options);
        }


        [TestInitialize]
        public void Initialize()
        {
          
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
