using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzPackingLineInPeriodsConfiguration : EntityTypeConfiguration<FrzPackingLineInPeriods>
    {
        public FrzPackingLineInPeriodsConfiguration() : this("dbo") { }

        public FrzPackingLineInPeriodsConfiguration(string shema)
        {
            ToTable("FrzPackingLineInPeriods", shema);
            HasKey(x => x.PipID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            //Ignore(x => x.DateEnd);
            //Ignore(x => x.DateBegin);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzPackingLineInPeriods_I")
                )
            .Update(u => u.HasName("FrzPackingLineInPeriods_U"))
            );
        }
    }
}
