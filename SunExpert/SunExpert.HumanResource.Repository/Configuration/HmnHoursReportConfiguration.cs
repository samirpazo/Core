using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnHoursReportConfiguration : EntityTypeConfiguration<HmnHoursReport>
    {
        public HmnHoursReportConfiguration() : this("dbo") { }
        public HmnHoursReportConfiguration(string schema)
        {
            ToTable("HmnHoursReport", schema);
            HasKey(x => x.HrtID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnHoursReport_I"))
             .Update(u =>
                u.HasName("dbo.HmnHoursReport_U"))
            );
        }
    }
}






