using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzPackingLossConfiguration : EntityTypeConfiguration<FrzPackingLoss>
    {
        public FrzPackingLossConfiguration() : this("dbo") { }

        public FrzPackingLossConfiguration(string shema)
        {
            ToTable("FrzPackingLoss", shema);
            HasKey(x => x.FplID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzPackingLoss_I")
                )
            .Update(u => u.HasName("FrzPackingLoss_U"))
            );
        }
    }
}
