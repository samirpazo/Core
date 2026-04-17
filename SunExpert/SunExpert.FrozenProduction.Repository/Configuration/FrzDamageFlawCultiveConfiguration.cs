using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzDamageFlawCultiveConfiguration : EntityTypeConfiguration<FrzDamageFlawCultive>
    {
        public FrzDamageFlawCultiveConfiguration() : this("dbo") { }

        public FrzDamageFlawCultiveConfiguration(string schema)
        {
            ToTable("FrzDamageFlawCultive", schema);
            HasKey(x => x.DfcID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzDamageFlawCultive_I")
                )
                .Update(u =>
                    u.HasName("FrzDamageFlawCultive_U")
                )
            );
        }
    }
}
