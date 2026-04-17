using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzChamberPrePackingDispatchConfiguration : EntityTypeConfiguration<FrzChamberPrePackingDispatch>
    {
        public FrzChamberPrePackingDispatchConfiguration() : this("dbo")
        {

        }

        public FrzChamberPrePackingDispatchConfiguration(string schema)
        {
            ToTable("FrzChamberPrePackingDispatch", schema);
            HasKey(x => x.PppID);

            Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzChamberPrePackingDispatch_I")
                 )

                .Update(u =>
                    u.HasName("dbo.FrzChamberPrePackingDispatch_U")
                )

            );
        }
    }
}
