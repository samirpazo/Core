using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzSamplingLocationSelectionConfiguration : EntityTypeConfiguration<FrzSamplingLocationSelection>
    {
        public FrzSamplingLocationSelectionConfiguration() : this("dbo") { }

        public FrzSamplingLocationSelectionConfiguration(string schema)
        {
            ToTable("FrzSamplingLocationSelection");
            HasKey(x => x.SlsID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzSamplingLocationSelection_I")
                )
            .Update(u =>
                u.HasName("FrzSamplingLocationSelection_U")
               )
            );
        }
    }
}
