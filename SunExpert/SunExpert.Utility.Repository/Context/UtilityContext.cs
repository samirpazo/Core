using System.Data.Entity;
using CodeFirstStoreFunctions;
using SunExpert.Utility.Repository.Configuration;
using SunExpert.Framework.DataContext;

namespace SunExpert.Utility.Repository
{
    public partial class UtilityContext : ContextDbContext
    {
        #region Constructor
        static UtilityContext()
        {
            Database.SetInitializer<UtilityContext>(null);
        }
        internal UtilityContext() : base() { }
        internal UtilityContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion

        #region Entity


        #endregion

        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Configurations.Add(new TltCheckListConfiguration());
            modelBuilder.Configurations.Add(new TltCheckListDetailConfiguration());
            modelBuilder.Configurations.Add(new TltCheckListUserConfiguration());
            modelBuilder.Configurations.Add(new TltTaskConfiguration());
            modelBuilder.Configurations.Add(new TltTaskConditionConfiguration());
            modelBuilder.Configurations.Add(new TltTaskUsersConfiguration());
            modelBuilder.Configurations.Add(new TltTaskProyectConfiguration());
            modelBuilder.Configurations.Add(new TltTaskProyectPermitConfiguration());
            modelBuilder.Configurations.Add(new TltTaskProyectTargetConfiguration());

            modelBuilder.Conventions.Add(new FunctionsConvention<UtilityContext>("dbo"));

        }

        #endregion
    }
}
