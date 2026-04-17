using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzPackingSealedBagsConfiguration : EntityTypeConfiguration<FrzPackingSealedBags>
    {
        public FrzPackingSealedBagsConfiguration() : this("dbo") { }

        public FrzPackingSealedBagsConfiguration(string shema)
        {
            ToTable("FrzPackingSealedBags", shema);
            HasKey(x => x.PssID);

            Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzPackingSealedBags_I")
                )
            .Update(u => u.HasName("FrzPackingSealedBags_U"))
            );
        }
    }
}
