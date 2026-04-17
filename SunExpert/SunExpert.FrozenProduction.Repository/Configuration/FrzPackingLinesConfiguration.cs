using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public class FrzPackingLinesConfiguration : EntityTypeConfiguration<FrzPackingLines>
    {
        public FrzPackingLinesConfiguration() : this("dbo") { }

        public FrzPackingLinesConfiguration(string shema)
        {
            ToTable("FrzPackingLines", shema);
            HasKey(x => x.PklID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzPackingLines_I")
                )
            .Update(u => u.HasName("FrzPackingLines_U"))
            );
        }
    }
}
