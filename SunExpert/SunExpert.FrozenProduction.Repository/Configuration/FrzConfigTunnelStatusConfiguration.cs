using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal class FrzConfigTunnelStatusConfiguration : EntityTypeConfiguration<FrzConfigTunnelStatus>
    {
        public FrzConfigTunnelStatusConfiguration() : this("dbo") { }

        public FrzConfigTunnelStatusConfiguration(string schema)
        {
            ToTable("FrzConfigTunnelStatus", schema);
            HasKey(x => x.CtsID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzConfigTunnelStatus_I")
                )
                .Update(u =>
                    u.HasName("FrzConfigTunnelStatus_U")
                )
            );
        }
    }
}
