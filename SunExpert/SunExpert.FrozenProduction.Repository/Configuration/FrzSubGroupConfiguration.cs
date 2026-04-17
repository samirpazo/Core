using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzSubGroupConfiguration : EntityTypeConfiguration<FrzSubGroup>
    {
        public FrzSubGroupConfiguration() : this("dbo") { }

        public FrzSubGroupConfiguration(string shema)
        {
            ToTable("FrzSubGroup", shema);
            HasKey(x => x.FsgID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzSubGroup_I")
                )
            .Update(u => u.HasName("FrzSubGroup_U"))
            );
        }
    }
}
