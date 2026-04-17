using System.Data.Entity;
using CodeFirstStoreFunctions;
using SunExpert.Framework.DataContext;

namespace SunExpert.Helper.Repository
{//hjudhud
    public partial class HelperContext : ContextDbContext
    {
        #region Constructor
        static HelperContext()
        {
            Database.SetInitializer<HelperContext>(null);
        }
        internal HelperContext() : base() { }
        internal HelperContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion

        #region Entity

        #endregion

        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Conventions.Add(new FunctionsConvention<HelperContext>("dbo"));
        }
        #endregion

    }
}
