using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzPackingLinesInProcessConfiguration : EntityTypeConfiguration<FrzPackingLinesInProcess>
    {
        public FrzPackingLinesInProcessConfiguration() : this("dbo") { }

        public FrzPackingLinesInProcessConfiguration(string shema)
        {
            ToTable("FrzPackingLinesInProcess", shema);
            HasKey(x => x.PliID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            //Ignore(x => x.DateBegin);
            Ignore(x => x.DateEnd);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzPackingLinesInProcess_I")
                )
            .Update(u => u.HasName("FrzPackingLinesInProcess_U"))
            );
        }
    }
}
