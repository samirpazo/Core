using System.Data.Entity.ModelConfiguration;
using SunExpert.QueryManager.Domain.Entity;

namespace SunExpert.QueryManager.Repository
{
    internal sealed class QryConfigurationConfiguration : EntityTypeConfiguration<QryConfiguration>
    {

        public QryConfigurationConfiguration() : this("dbo") { }

        public QryConfigurationConfiguration(string schema)
        {
            ToTable("QryConfiguration");
            HasKey(x => x.QryID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("QryConfiguration_I")
                )
            .Update(u =>
                u.HasName("QryConfiguration_U")
               )
            );
        }

    }
}
