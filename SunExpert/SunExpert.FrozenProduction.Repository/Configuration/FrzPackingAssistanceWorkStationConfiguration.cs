using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzPackingAssistanceWorkStationConfiguration : EntityTypeConfiguration<FrzPackingAssistanceWorkStation>
    {
        public FrzPackingAssistanceWorkStationConfiguration() : this("dbo") { }

        public FrzPackingAssistanceWorkStationConfiguration(string shema)
        {
            ToTable("FrzPackingAssistanceWorkStation", shema);
            HasKey(x => x.PawID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzPackingAssistanceWorkStation_I")
                )
            .Update(u => u.HasName("FrzPackingAssistanceWorkStation_U"))
            );
        }
    }
}
