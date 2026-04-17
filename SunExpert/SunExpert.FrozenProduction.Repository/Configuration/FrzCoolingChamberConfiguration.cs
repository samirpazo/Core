using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzCoolingChamberConfiguration : EntityTypeConfiguration<FrzCoolingChamber>
    {
        public FrzCoolingChamberConfiguration() : this("dbo") { }

        public FrzCoolingChamberConfiguration(string schema)
        {
            ToTable("FrzCoolingChamber");
            HasKey(x => x.CchID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzCoolingChamber_I")
                )
            .Update(u =>
                u.HasName("FrzCoolingChamber_U")
               )
            );
        }
    }
}
