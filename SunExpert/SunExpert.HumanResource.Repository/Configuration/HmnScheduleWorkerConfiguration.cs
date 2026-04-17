using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository.Configuration
{
    public class HmnScheduleWorkerConfiguration : EntityTypeConfiguration<HmnScheduleWorker>
    {
        public HmnScheduleWorkerConfiguration() : this("dbo")
        {

        }

        public HmnScheduleWorkerConfiguration(string schema)
        {
            ToTable("HmnScheduleWorker", schema);
            HasKey(x => x.SdwID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnScheduleWorker_I"))
                .Update(u => u.HasName("dbo.HmnScheduleWorker_U"))
            );
        }
    }
}
