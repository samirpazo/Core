using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzFruitStateConfiguration : EntityTypeConfiguration<FrzFruitState>
    {
        public FrzFruitStateConfiguration() : this("dbo") { }

        public FrzFruitStateConfiguration(string schema)
        {
            ToTable("FrzFruitState");
            HasKey(x => x.FtsID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzFruitState_I")
                )
            .Update(u =>
                u.HasName("FrzFruitState_U")
               )
            );
        }
    }
}
