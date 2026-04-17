using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public class HmnWorkerFingerprintConfiguration : EntityTypeConfiguration<HmnWorkerFingerprint>
    {
        public HmnWorkerFingerprintConfiguration() : this("dbo") { }

        public HmnWorkerFingerprintConfiguration(string schema)
        {
            ToTable("HmnWorkerFingerprint", schema);
            HasKey(x => x.WfpID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnWorkerFingerprint_I"))
            //.Update(u => u.HasName("dbo.HmnHoliday_U"))
            );
        }
    }
}
