using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public class HmnSchedulesConfiguration : EntityTypeConfiguration<HmnSchedules>
    {
        public HmnSchedulesConfiguration() : this("dbo") { }

        public HmnSchedulesConfiguration(string schema)
        {
            ToTable("HmnSchedules", schema);
            HasKey(x => x.SdsID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("HmnSchedules_I"))
                .Update(u => u.HasName("HmnSchedules_U"))
                );
        }
    }
}
