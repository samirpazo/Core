
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain.Entity;

namespace SunExpert.Security.Repository.Configuration
{
    public class HmnAgreementCriticalityConfiguration : EntityTypeConfiguration<HmnAgreementCriticality>
    {
        public HmnAgreementCriticalityConfiguration() : this("dbo") { }
        public HmnAgreementCriticalityConfiguration(string schema)
        {
            ToTable("HmnAgreementCriticality", schema);
            HasKey(x => x.AcyID);
            Property(x => x.AcyID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("HmnAgreementCriticality_I")

            )
            .Update(u =>
                u.HasName("HmnAgreementCriticality_U")

            )
        );
        }
    }
}


