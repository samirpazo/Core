using System.Data.Entity;
using CodeFirstStoreFunctions;
using Sunexpert.Treasury.Repository.Configuration;
using SunExpert.Framework.DataContext;

namespace Sunexpert.Treasury.Repository
{

    public partial class TreasuryContext : ContextDbContext
    {
        #region Constructor
        static TreasuryContext()
        {
            Database.SetInitializer<TreasuryContext>(null);
        }
        internal TreasuryContext() : base() { }
        internal TreasuryContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion

        #region Entity


        #endregion

        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Configurations.Add(new TrsPaymentSchedulingConfiguration());
            modelBuilder.Configurations.Add(new TrsPaymentSchedulingDetailConfiguration());

            modelBuilder.Conventions.Add(new FunctionsConvention<TreasuryContext>("dbo"));

        }

        #endregion
    }
}
