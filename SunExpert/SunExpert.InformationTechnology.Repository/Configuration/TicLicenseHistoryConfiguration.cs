using SunExpert.InformationTechnology.Domain.Entity;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicLicenseHistoryConfiguration : EntityTypeConfiguration<TicLicenseHistory>
    {
        public TicLicenseHistoryConfiguration() : this("dbo") { }

        public TicLicenseHistoryConfiguration(string schema)
        {
            ToTable("TicLicenseHistory", schema);
            HasKey(x => x.TlhID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("TicLicenseHistory_I")
                )

                .Update(u =>
                    u.HasName("TicLicenseHistory_U")
                )
            );
        }
    }
}
