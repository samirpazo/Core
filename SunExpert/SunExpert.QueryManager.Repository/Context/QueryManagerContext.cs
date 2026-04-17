using System.Data.Entity;
using CodeFirstStoreFunctions;
using SunExpert.Framework.DataContext;
using SunExpert.QueryManager.Repository.Configuration;

namespace SunExpert.QueryManager.Repository
{
    public partial class QueryManagerContext : ContextDbContext
    {
        static QueryManagerContext()
        {
            Database.SetInitializer<QueryManagerContext>(null);
        }

        internal QueryManagerContext() : base() { }

        internal QueryManagerContext(string nameOrConnectionString) : base(nameOrConnectionString) { }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Conventions.Add(new FunctionsConvention<QueryManagerContext>("dbo"));

            modelBuilder.Configurations.Add(new QryConfigurationConfiguration());
            modelBuilder.Configurations.Add(new QryConfigurationDetailConfiguration());
            modelBuilder.Configurations.Add(new QryConfigurationPermissionUserConfiguration());
        }

    }
}
