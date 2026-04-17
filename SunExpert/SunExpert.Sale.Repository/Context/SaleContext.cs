using System.Data.Entity;
using CodeFirstStoreFunctions;
using SunExpert.Framework.DataContext;
using SunExpert.Sale.Repository.Configuration;

namespace SunExpert.Sale.Repository
{
    public partial class SaleContext : ContextDbContext
    {
        #region Constructor
        static SaleContext()
        {
            Database.SetInitializer<SaleContext>(null);
        }
        internal SaleContext() : base() { }
        internal SaleContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Configurations.Add(new SleConfigurationCostConfiguration());
            modelBuilder.Configurations.Add(new SleCriteriaAdvanceConfiguration());
            modelBuilder.Configurations.Add(new SleCriteriaCollectionConfiguration());
            modelBuilder.Configurations.Add(new SleProjectionWeekConfiguration());
            modelBuilder.Configurations.Add(new SleProjectionWeekDetailConfiguration());
            modelBuilder.Configurations.Add(new SleBillingConfiguration());
            modelBuilder.Configurations.Add(new SleSaleProgramConfiguration());
            modelBuilder.Configurations.Add(new SleSaleProgramDetailConfiguration());
            modelBuilder.Configurations.Add(new SlePreCampaignPaymentConfiguration());
            modelBuilder.Configurations.Add(new SleDriverCommitmentConfiguration());
            modelBuilder.Configurations.Add(new SleCampaignSalesOrderConfiguration());
            modelBuilder.Configurations.Add(new SleSalesOrdersConfiguration());
            modelBuilder.Configurations.Add(new SleStatementConfiguration());
            modelBuilder.Configurations.Add(new SleStatementRegisterConfiguration());

            modelBuilder.Conventions.Add(new FunctionsConvention<SaleContext>("dbo"));
        }
    }
}
