using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal class FrzConfigurationFrozenConfiguration : EntityTypeConfiguration<FrzConfigurationFrozen>
    {
        public FrzConfigurationFrozenConfiguration() : this("dbo") { }

        public FrzConfigurationFrozenConfiguration(string schema)
        {
            ToTable("FrzConfigurationFrozen", schema);
            HasKey(x => x.CgfID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzConfigurationFrozen_I")
                )
                .Update(u =>
                    u.HasName("FrzConfigurationFrozen_U")
                )
            );
        }
    }
}
