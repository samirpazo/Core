using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzChamberPickingConfiguration : EntityTypeConfiguration<FrzChamberPicking>
    {
        public FrzChamberPickingConfiguration() : this("dbo") { }

        public FrzChamberPickingConfiguration(string schem)
        {
            ToTable("FrzChamberPicking");
            HasKey(x => x.ChpID);
            Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzChamberPicking_I")
                )
            .Update(u =>
                u.HasName("FrzChamberPicking_U")
               )
            );
        }
    }
}
