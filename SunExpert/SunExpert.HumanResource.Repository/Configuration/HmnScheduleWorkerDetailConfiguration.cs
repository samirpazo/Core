using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnScheduleWorkerDetailConfiguration : EntityTypeConfiguration<HmnScheduleWorkerDetail>
    {
        public HmnScheduleWorkerDetailConfiguration() : this("dbo")
        {

        }

        public HmnScheduleWorkerDetailConfiguration(string schema)
        {
            ToTable("HmnScheduleWorkerDetail", schema);
            HasKey(x => x.SdwID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnScheduleWorkerDetail_I"))
                .Update(u => u.HasName("dbo.HmnScheduleWorkerDetail_I"))
            );
        }
    }
}
