using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzCalifornianConfiguration : EntityTypeConfiguration<FrzCalifornian>
    {
        public FrzCalifornianConfiguration() : this("dbo") { }

        public FrzCalifornianConfiguration(string schem)
        {
            ToTable("FrzCalifornianMaturation");
            HasKey(x => x.ClfID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzCalifornianMaturation_I")
                )
            .Update(u =>
                u.HasName("FrzCalifornianMaturation_U")
               )
            );
        }
    }
}
