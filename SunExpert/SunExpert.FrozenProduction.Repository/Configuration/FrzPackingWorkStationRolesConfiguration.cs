using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzPackingWorkStationRolesConfiguration : EntityTypeConfiguration<FrzPackingWorkStationRoles>
    {
        public FrzPackingWorkStationRolesConfiguration() : this("dbo") { }

        public FrzPackingWorkStationRolesConfiguration(string schema)
        {
            ToTable("FrzPackingWorkStationRoles", schema);
            HasKey(x => x.WsrID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzPackingWorkStationRoles_I")
                )
                .Update(u =>
                    u.HasName("FrzPackingWorkStationRoles_U")
                )
            );
        }
    }
}
