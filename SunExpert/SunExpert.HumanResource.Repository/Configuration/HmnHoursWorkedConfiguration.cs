using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnHoursWorkedConfiguration : EntityTypeConfiguration<HmnScheduleCache>
    {
        public HmnHoursWorkedConfiguration() : this("dbo.HmnScheduleCache") { }
        public HmnHoursWorkedConfiguration(string schema)
        {
            ToTable("HmnScheduleCache", schema);
            HasKey(x => x.CacheID);

            //MapToStoredProcedures(x =>
            //x.Insert(i =>
            //    i.HasName("dbo.HmnHoursReport_I"))
            // .Update(u =>
            //    u.HasName("dbo.HmnHoursReport_U"))
            //);
        }
    }
}






