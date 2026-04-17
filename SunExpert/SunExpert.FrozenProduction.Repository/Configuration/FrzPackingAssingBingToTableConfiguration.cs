using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzPackingAssingBingToTableConfiguration : EntityTypeConfiguration<FrzPackingAssingBingToTable>
    {
        public FrzPackingAssingBingToTableConfiguration() : this("dbo") { }

        public FrzPackingAssingBingToTableConfiguration(string shema)
        {
            ToTable("FrzPackingAssingBingToTable", shema);
            HasKey(x => x.PabID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzPackingAssingBingToTable_I")
                )
            .Update(u => u.HasName("FrzPackingAssingBingToTable_U"))
            );
        }
    }
}
