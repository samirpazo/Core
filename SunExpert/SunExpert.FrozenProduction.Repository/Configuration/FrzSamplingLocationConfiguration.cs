using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzSamplingLocationConfiguration : EntityTypeConfiguration<FrzSamplingLocation>
    {
        public FrzSamplingLocationConfiguration() : this("dbo") { }

        public FrzSamplingLocationConfiguration(string schema)
        {
            ToTable("FrzSamplingLocation");
            HasKey(x => x.SplID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzSamplingLocation_I")
                )
            .Update(u =>
                u.HasName("FrzSamplingLocation_U")
               )
            );
        }
    }
}
