
using System.Data.Entity;
using CodeFirstStoreFunctions;
using SunExpert.ExternalTrade.Repository.Configuration;
using SunExpert.Framework.DataContext;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeContext : ContextDbContext
    {
        #region Constructor
        static ExternalTradeContext()
        {
            Database.SetInitializer<ExternalTradeContext>(null);

        }
        internal ExternalTradeContext() : base() { }
        internal ExternalTradeContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Configurations.Add(new ExtShippingConfiguration());
            modelBuilder.Configurations.Add(new ExtShipConfiguration());
            modelBuilder.Configurations.Add(new ExtTypeTransportLineConfiguration());
            modelBuilder.Configurations.Add(new ExtSealConfiguration());

            //EMBARQUE 
            modelBuilder.Configurations.Add(new ExtShipmentConfiguration());
            modelBuilder.Configurations.Add(new ExtShipmentNotifierConfiguration());

            modelBuilder.Configurations.Add(new ExtLiquidationConfiguration());
            modelBuilder.Configurations.Add(new ExtLiquidationDetailConfiguration());
            modelBuilder.Configurations.Add(new ExtLiquidationExpenseConfiguration());

            modelBuilder.Configurations.Add(new ExtCustomerContactConfiguration());
            modelBuilder.Configurations.Add(new ExtCustomerContactEmailConfiguration());
            modelBuilder.Configurations.Add(new ExtCustomerContactNotificationConfiguration());
            modelBuilder.Configurations.Add(new ExtProvisionalNotesConfiguration());

            modelBuilder.Conventions.Add(new FunctionsConvention<ExternalTradeContext>("dbo"));
        }
    }
}