using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public class HmnWorkerFingerprintTempConfiguration : EntityTypeConfiguration<HmnWorkerFingerprintTemp>
    {
        public HmnWorkerFingerprintTempConfiguration() : this("dbo") { }

        public HmnWorkerFingerprintTempConfiguration(string schema)
        {
            ToTable("HmnWorkerFingerprintTemp", schema);
            HasKey(x => x.WftID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnWorkerFingerprintTemp_I"))
                .Update(u => u.HasName("dbo.HmnWorkerFingerprintTemp_U"))
            );
        }
    }
}
