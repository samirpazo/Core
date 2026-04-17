using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public class HmnBiometricWorkerConfiguration : EntityTypeConfiguration<HmnBiometricWorker>
    {
        public HmnBiometricWorkerConfiguration() : this("dbo") { }

        public HmnBiometricWorkerConfiguration(string schema)
        {
            ToTable("HmnBiometricWorker", schema);
            HasKey(x => x.BiwID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("HmnBiometricWorker_I"))
                .Update(u => u.HasName("HmnBiometricWorker_U"))
                );
        }
    }
}
