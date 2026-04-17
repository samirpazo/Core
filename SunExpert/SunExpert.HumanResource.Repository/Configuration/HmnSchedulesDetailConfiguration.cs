using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public class HmnSchedulesDetailConfiguration : EntityTypeConfiguration<HmnSchedulesDetail>
    {
        public HmnSchedulesDetailConfiguration() : this("dbo") { }

        public HmnSchedulesDetailConfiguration(string schema)
        {
            ToTable("HmnSchedulesDetail", schema);
            HasKey(x => x.SddID);
            HasRequired(b => b.HmnSchedules).WithMany(a => a.itemsDetail).HasForeignKey(b => b.SdsID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("HmnSchedulesDetail_I"))
                .Update(u => u.HasName("HmnSchedulesDetail_U"))
                );
        }
    }
}
