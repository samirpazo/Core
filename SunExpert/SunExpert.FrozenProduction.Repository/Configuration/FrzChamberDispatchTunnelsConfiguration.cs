using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzChamberDispatchTunnelsConfiguration : EntityTypeConfiguration<FrzChamberDispatchTunnels>
    {
        public FrzChamberDispatchTunnelsConfiguration() : this("dbo") { }

        public FrzChamberDispatchTunnelsConfiguration(string shema)
        {
            ToTable("FrzChamberDispatchTunnels", shema);
            HasKey(x => x.CdtID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzChamberDispatchTunnels_I")
                )
            .Update(u => u.HasName("FrzChamberDispatchTunnels_U"))
            );
        }
    }
}
