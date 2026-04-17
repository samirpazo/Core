using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzTechnicalspecificationsByCultiveConfiguration : EntityTypeConfiguration<FrzTechnicalspecificationsByCultive>
    {
        public FrzTechnicalspecificationsByCultiveConfiguration() : this("dbo") { }

        public FrzTechnicalspecificationsByCultiveConfiguration(string schema)
        {
            ToTable("FrzTechnicalspecificationsByCultive", schema);
            HasKey(x => x.fsaId);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzTechnicalspecificationsByCultive_I")
                )
                .Update(u =>
                    u.HasName("FrzTechnicalspecificationsByCultive_U")
                )
            );
        }
    }
}
