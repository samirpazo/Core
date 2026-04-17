using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzChamberPrePackingConfiguration : EntityTypeConfiguration<FrzChamberPrePacking>
    {
        public FrzChamberPrePackingConfiguration() : this("dbo") { }

        public FrzChamberPrePackingConfiguration(string shema)
        {
            ToTable("FrzChamberPrePacking", shema);
            HasKey(x => x.CppID);

            Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzChamberPrePacking_I")
                )
            .Update(u => u.HasName("FrzChamberPrePacking_U"))
            );
        }
    }
}
