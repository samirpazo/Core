using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzChamberDispatchTunnelsChamberConfiguration : EntityTypeConfiguration<FrzChamberDispatchTunnelsChamber>
    {
        public FrzChamberDispatchTunnelsChamberConfiguration() : this("dbo") { }

        public FrzChamberDispatchTunnelsChamberConfiguration(string shema)
        {
            ToTable("FrzChamberDispatchTunnelsChamber", shema);
            HasKey(x => x.CdtID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzChamberDispatchTunnelsChamber_I")
                )
            .Update(u => u.HasName("FrzChamberDispatchTunnelsChamber_U"))
            );
        }
    }
}
