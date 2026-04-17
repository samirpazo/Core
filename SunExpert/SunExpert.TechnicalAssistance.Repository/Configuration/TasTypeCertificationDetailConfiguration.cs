using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasTypeCertificationDetailConfiguration : EntityTypeConfiguration<TasTypeCertificationDetail>
    {
        public TasTypeCertificationDetailConfiguration() : this("dbo") { }

        public TasTypeCertificationDetailConfiguration(string schema)
        {
            ToTable("TasTypeCertificationDetailConfiguration", schema);
            //HasKey(x => x.VrtID);
            // Property(x => x.VrtID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasTypeCertificationDetail_I"))


            .Update(u =>
                u.HasName("dbo.TasTypeCertificationDetail_U")
             ));
        }
    }
}

