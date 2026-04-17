using CodeFirstStoreFunctions;
using SunExpert.Framework.DataContext;
using SunExpert.Quality.Repository.Configuration;
using System.Data.Entity;

namespace SunExpert.Quality.Repository
{
    public partial class QualityContext : ContextDbContext
    {
        static QualityContext()
        {
            Database.SetInitializer<QualityContext>(null);
        }

        internal QualityContext() : base() { }
        internal QualityContext(string nameOrConnectionString) : base(nameOrConnectionString) { }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Conventions.Add(new FunctionsConvention<QualityContext>("dbo"));

            modelBuilder.Configurations.Add(new QaRawMaterialSupplierConfiguration());

        }
    }
}
