using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    public class PrfScaffoldConfiguration : EntityTypeConfiguration<PrfScaffold>
    {

        public PrfScaffoldConfiguration() : this("dbo")
        {

        }

        public PrfScaffoldConfiguration(string schema)
        {
            ToTable("PrfScaffold", schema);
            HasKey(x => x.ScfId);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.PrfScaffold_I"))
                .Update(u => u.HasName("dbo.PrfScaffold_U"))
            );
        }
    }
}
