using System.Data.Entity;
using CodeFirstStoreFunctions;
using SunExpert.Framework.DataContext;
using SunExpert.Logistics.Repository.Configuration;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext : ContextDbContext
    {
        #region Constructor
        static LogisticsContext()
        {
            Database.SetInitializer<LogisticsContext>(null);
        }
        internal LogisticsContext() : base() { }
        internal LogisticsContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion



        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Configurations.Add(new LgsRequirementConfiguration());
            modelBuilder.Configurations.Add(new LgsRequirementPermitConfiguration());
            modelBuilder.Configurations.Add(new LgsRequirementDetailConfiguration());
            modelBuilder.Configurations.Add(new LgsOrderPurchaseConfiguration());
            modelBuilder.Configurations.Add(new LgsOrderPurchaseDetailConfiguration());
            modelBuilder.Configurations.Add(new LgsInventoryExitConfiguration());
            modelBuilder.Configurations.Add(new LgsInventoryExitDetailConfiguration());
            modelBuilder.Configurations.Add(new LgsSupplierConfiguration());
            modelBuilder.Configurations.Add(new LgsQuoteDetailConfiguration());
            modelBuilder.Configurations.Add(new LgsQuoteConfiguration());
            modelBuilder.Configurations.Add(new LgsQuoteGroupConfiguration());
            modelBuilder.Configurations.Add(new LgsItemsGroupArticleConfiguration());
            modelBuilder.Configurations.Add(new LgsRequirementDetailReleasedConfiguration());
            modelBuilder.Configurations.Add(new LgsReferralGuideConfiguration());
            modelBuilder.Configurations.Add(new LgsReferralGuideDetailConfiguration());
            modelBuilder.Configurations.Add(new LgsReferralGuideRelatedDocumentConfiguration());
            modelBuilder.Configurations.Add(new LgsReferralGuideVehicleConfiguration());
            modelBuilder.Configurations.Add(new LgsReferralGuideDriverConfiguration());
            modelBuilder.Configurations.Add(new LgsRequirementMovementConfiguration());
            modelBuilder.Configurations.Add(new LgsExitSealsConfiguration());
            modelBuilder.Configurations.Add(new LgsQuotationConfiguration());
            modelBuilder.Configurations.Add(new LgsQuotationDetailConfiguration());
            modelBuilder.Configurations.Add(new LgsQuotationDetailGroupConfiguration());
            modelBuilder.Configurations.Add(new LgsQuotationSupplierConfiguration());
            //  modelBuilder.Configurations.Add(new LgsArticleConfiguration());
            modelBuilder.Conventions.Add(new FunctionsConvention<LogisticsContext>("dbo"));

        }
        #endregion
    }
}
