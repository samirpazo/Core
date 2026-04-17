using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace Sunexpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzZoomSelectionConfiguration : EntityTypeConfiguration<FrzZoomSelection>
    {
        public FrzZoomSelectionConfiguration() : this("dbo") { }

        public FrzZoomSelectionConfiguration(string schema)
        {
            ToTable("FzsZoomSelection", schema);
            HasKey(x => x.FzsID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.FrzZoomSelection_I")
                )
            .Update(u =>
                u.HasName("dbo.FrzZoomSelection_U")
               )
            );
        }
    }
}