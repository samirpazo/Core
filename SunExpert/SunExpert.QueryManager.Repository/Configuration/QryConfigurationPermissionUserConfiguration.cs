using System.Data.Entity.ModelConfiguration;
using SunExpert.QueryManager.Domain.Entity;

namespace SunExpert.QueryManager.Repository.Configuration
{
    internal sealed class QryConfigurationPermissionUserConfiguration : EntityTypeConfiguration<QryConfigurationPermissionUser>
    {
        public QryConfigurationPermissionUserConfiguration() : this("dbo") { }

        public QryConfigurationPermissionUserConfiguration(string schema)
        {
            ToTable("QryConfigurationPermissionUser");
            HasKey(x => x.CpuID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("QryConfigurationPermissionUser_I")
                )
            .Update(u =>
                u.HasName("QryConfigurationPermissionUser_U")
               )
            );
        }
    }
}
