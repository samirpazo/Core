using System.Data.Entity;
using CodeFirstStoreFunctions;

using SunExpert.Framework.DataContext;

namespace SunExpert.Crm.Repository
{
    public partial class CrmContext : ContextDbContext
    {
        #region Constructor
        static CrmContext()
        {
            Database.SetInitializer<CrmContext>(null);
        }
        internal CrmContext() : base() { }
        internal CrmContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion

        #region Entity


        #endregion

        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //modelBuilder.Configurations.Add(new TltCheckListConfiguration());

            modelBuilder.Conventions.Add(new FunctionsConvention<CrmContext>("dbo"));

        }

        #endregion
    }
}
