
using System.Data.Entity;
using CodeFirstStoreFunctions;
using SunExpert.Framework.DataContext;
using SunExpert.SupplyChain.Repository.Configuration;

namespace SunExpert.SupplyChain.Repository
{
    public partial class SupplyChainContext : ContextDbContext
    {
        #region Constructor
        static SupplyChainContext()
        {
            Database.SetInitializer<SupplyChainContext>(null);
        }

        internal SupplyChainContext() : base() { }
        internal SupplyChainContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion

        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Conventions.Add(new FunctionsConvention<SupplyChainContext>("dbo"));

            modelBuilder.Configurations.Add(new SpcCarrierConfiguration());
            modelBuilder.Configurations.Add(new SpcDocumentConfiguration());
            modelBuilder.Configurations.Add(new SpcTrafficViolationConfiguration());

        }
        #endregion
    }
}
