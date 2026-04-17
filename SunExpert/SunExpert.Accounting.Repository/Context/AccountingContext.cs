using CodeFirstStoreFunctions;
using SunExpert.Accounting.Repository.Configuration;
using SunExpert.Framework.DataContext;
using System.Data.Entity;

namespace SunExpert.Accounting.Repository
{
    public partial class AccountingContext : ContextDbContext
    {
        #region Constructor
        static AccountingContext()
        {
            Database.SetInitializer<AccountingContext>(null);
        }
        internal AccountingContext() : base() { }
        internal AccountingContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion

        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Configurations.Add(new CntInvoicesXMLConfiguration());
            modelBuilder.Configurations.Add(new CntInvoicesXMLDetailConfiguration());
            modelBuilder.Configurations.Add(new CntbudgetConfiguration());
            modelBuilder.Configurations.Add(new CntbudgetDetailConfiguration());
            modelBuilder.Configurations.Add(new CntAccountingPeriodConfiguration());
            modelBuilder.Configurations.Add(new CntBudgetAgileConfiguration());
            modelBuilder.Conventions.Add(new FunctionsConvention<AccountingContext>("dbo"));

        }

        #endregion
    }
}
