using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzPackingSealersBagConfiguration : EntityTypeConfiguration<FrzPackingSealersBag>
    {
        public FrzPackingSealersBagConfiguration() : this("dbo") { }

        public FrzPackingSealersBagConfiguration(string shema)
        {
            ToTable("FrzPackingSealersBag", shema);
            HasKey(x => x.PsbID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzPackingSealersBag_I")
                )
            .Update(u => u.HasName("FrzPackingSealersBag_U"))
            );
        }
    }
}
