using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzPackingArmedBoxConfiguration : EntityTypeConfiguration<FrzPackingArmedBox>
    {
        public FrzPackingArmedBoxConfiguration() : this("dbo")
        {

        }
        public FrzPackingArmedBoxConfiguration(string schema)
        {
            ToTable("FrzPackingArmedBox", schema);
            HasKey(x => x.PaxID);

            Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzPackingArmedBox_I")
                 )
                .Update(u =>
                    u.HasName("FrzPackingArmedBox_U")
                )

            );
        }
    }
}
