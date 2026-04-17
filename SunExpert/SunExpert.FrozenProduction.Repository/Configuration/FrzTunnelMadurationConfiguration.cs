using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace Sunexpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzTunnelMadurationConfiguration : EntityTypeConfiguration<FrzTunnelMaduration>
    {
        public FrzTunnelMadurationConfiguration() : this("dbo") { }

        public FrzTunnelMadurationConfiguration(string schema)
        {
            ToTable("FrzTunnelMaduration", schema);
            HasKey(x => x.FtmID);




            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.FrzTunnelMaduration_I")
                )
            .Update(u =>
                u.HasName("dbo.FrzTunnelMaduration_U")
               )
            );
        }
    }
}