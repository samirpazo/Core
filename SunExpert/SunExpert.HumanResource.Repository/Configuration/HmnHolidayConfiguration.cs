using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public class HmnHolidayConfiguration : EntityTypeConfiguration<HmnHoliday>
    {
        public HmnHolidayConfiguration() : this("dbo") { }

        public HmnHolidayConfiguration(string schema)
        {
            ToTable("HmnHoliday", schema);
            HasKey(x => x.HldId);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnHoliday_I"))
                .Update(u => u.HasName("dbo.HmnHoliday_U"))
            );
        }
    }
}
