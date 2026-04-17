using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzDisinfectedSelectionConfiguration : EntityTypeConfiguration<FrzDisinfectedSelection>
    {
        public FrzDisinfectedSelectionConfiguration() : this("dbo") { }

        public FrzDisinfectedSelectionConfiguration(string schema)
        {
            ToTable("FrzDisinfectedSelection");
            HasKey(x => x.DssID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzDisinfectedSelection_I")
                 )

                .Update(u =>
                    u.HasName("FrzDisinfectedSelection_U")
                )

            );
        }
    }
}
