using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public class HmnAdmonitionDocumentConfiguration : EntityTypeConfiguration<HmnAdmonitionDocument>
    {
        public HmnAdmonitionDocumentConfiguration() : this("dbo") { }
        public HmnAdmonitionDocumentConfiguration(string schema)
        {
            ToTable("HmnAdmonitionDocument", schema);
            HasKey(x => x.AdcID);
            Property(x => x.AdcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.AdcDate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnAdmonitionDocument_I")
                .Parameter(p => p.AdmID, "AdmID")
                .Parameter(p => p.AdcFileName, "AdcFileName")
                .Parameter(p => p.AdcObservation, "AdcObservation")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.HmnAdmonitionDocument_U")
                .Parameter(p => p.AdmID, "AdcID")
                .Parameter(p => p.AdmID, "AdmID")
                .Parameter(p => p.AdcFileName, "AdcFileName")
                .Parameter(p => p.AdcObservation, "AdcObservation")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
