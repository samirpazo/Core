using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public class FrzPackingAssistanceLineInProcessConfiguration : EntityTypeConfiguration<FrzPackingAssistanceLineInProcess>
    {
        public FrzPackingAssistanceLineInProcessConfiguration() : this("dbo") { }

        public FrzPackingAssistanceLineInProcessConfiguration(string shema)
        {
            ToTable("FrzPackingAssistanceLineInProcess", shema);
            HasKey(x => x.PalID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzPackingAssistanceLineInProcess_I")
                )
            .Update(u => u.HasName("FrzPackingAssistanceLineInProcess_U"))
            );
        }
    }
}
