using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzPackingWorkStationConfiguration : EntityTypeConfiguration<FrzPackingWorkStation>
    {
        public FrzPackingWorkStationConfiguration() : this("dbo") { }

        public FrzPackingWorkStationConfiguration(string shema)
        {
            ToTable("FrzPackingWorkStation", shema);
            HasKey(x => x.PwsID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzPackingWorkStation_I")
                )
            .Update(u => u.HasName("FrzPackingWorkStation_U"))
            );
        }
    }
}
