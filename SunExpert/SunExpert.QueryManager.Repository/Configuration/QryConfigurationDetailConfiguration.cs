using System.Data.Entity.ModelConfiguration;
using SunExpert.QueryManager.Domain.Entity;

namespace SunExpert.QueryManager.Repository
{
    internal sealed class QryConfigurationDetailConfiguration : EntityTypeConfiguration<QryConfigurationDetail>
    {

        public QryConfigurationDetailConfiguration() : this("dbo") { }


        public QryConfigurationDetailConfiguration(string schema)
        {
            ToTable("QryConfigurationDetail");
            HasKey(x => x.CfdID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("QryConfigurationDetail_I")
                )
            .Update(u =>
                u.HasName("QryConfigurationDetail_U")
               )
            );
        }

    }
}
