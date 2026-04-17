using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public class FrzPackingAssistanceLineOutProcessConfiguration : EntityTypeConfiguration<FrzPackingAssistanceLineOutProcess>
    {
        public FrzPackingAssistanceLineOutProcessConfiguration() : this("dbo") { }

        public FrzPackingAssistanceLineOutProcessConfiguration(string shema)
        {
            ToTable("FrzPackingAssistanceLineOutProcess", shema);
            HasKey(x => x.PaoID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzPackingAssistanceLineOutProcess_I")
                )
            .Update(u => u.HasName("FrzPackingAssistanceLineOutProcess_U"))
            );
        }
    }
}
