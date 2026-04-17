using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzPackingWorkStationProcessConfiguration : EntityTypeConfiguration<FrzPackingWorkStationProcess>
    {
        public FrzPackingWorkStationProcessConfiguration() : this("dbo") { }

        public FrzPackingWorkStationProcessConfiguration(string shema)
        {
            ToTable("FrzPackingWorkStationProcess", shema);
            HasKey(x => x.PwpID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzPackingWorkStationProcess_I")
                )
            .Update(u => u.HasName("FrzPackingWorkStationProcess_U"))
            );
        }
    }
}
