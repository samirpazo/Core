using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal class FrzCustomersMaturationConfiguration : EntityTypeConfiguration<FrzCustomersMaturation>
    {
        public FrzCustomersMaturationConfiguration() : this("dbo") { }

        public FrzCustomersMaturationConfiguration(string schema)
        {
            ToTable("FrzCustomersMaturation", schema);
            HasKey(x => x.CumId);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzCustomersMaturation_I")
                )
                .Update(u =>
                    u.HasName("FrzCustomersMaturation_U")
                )
            );
        }
    }
}
