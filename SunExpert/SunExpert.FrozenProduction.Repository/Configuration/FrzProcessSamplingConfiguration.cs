using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzProcessSamplingConfiguration : EntityTypeConfiguration<FrzProcessSampling>
    {
        public FrzProcessSamplingConfiguration() : this("dbo") { }

        public FrzProcessSamplingConfiguration(string schema)
        {
            ToTable("FrzProcessSampling", schema);
            HasKey(x => x.PcsID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzProcessSampling_I")
                )
                .Update(u =>
                    u.HasName("FrzProcessSampling_U")
                )
            );
        }
    }
}
