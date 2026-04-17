using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasTypeCertificationConfiguration : EntityTypeConfiguration<TasTypeCertification>
    {
        public TasTypeCertificationConfiguration() : this("dbo") { }

        public TasTypeCertificationConfiguration(string schema)
        {
            ToTable("TasTypeCertificationConfiguration", schema);
            //HasKey(x => x.VrtID);
            // Property(x => x.VrtID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasTypeCertification_I"))


            .Update(u =>
                u.HasName("dbo.TasTypeCertification_U")
             ));
        }
    }
}

