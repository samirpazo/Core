using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzPackingGroupConfiguration : EntityTypeConfiguration<FrzPackingGroup>
    {
        public FrzPackingGroupConfiguration() : this("dbo")
        {

        }
        public FrzPackingGroupConfiguration(string schema)
        {
            ToTable("FrzPackingGroup", schema);
            HasKey(x => x.PggID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzPackingGroup_I")
                 )
                .Update(u =>
                    u.HasName("FrzPackingGroup_U")
                )

            );
        }
    }
}
