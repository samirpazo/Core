using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzfrozenSamplingConfiguration : EntityTypeConfiguration<FrzfrozenSampling>
    {
        public FrzfrozenSamplingConfiguration() : this("dbo") { }

        public FrzfrozenSamplingConfiguration(string schema)
        {
            ToTable("FrzfrozenSampling", schema);
            HasKey(x => x.FfsID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.FrzfrozenSampling_I")
                )
            .Update(u =>
                u.HasName("dbo.FrzfrozenSampling_U")
               )
            );
        }
    }
}
