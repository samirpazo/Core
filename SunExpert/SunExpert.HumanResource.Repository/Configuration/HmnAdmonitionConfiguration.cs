using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public class HmnAdmonitionConfiguration : EntityTypeConfiguration<HmnAdmonition>
    {
        public HmnAdmonitionConfiguration() : this("dbo") { }
        public HmnAdmonitionConfiguration(string schema)
        {
            ToTable("HmnAdmonition", schema);
            HasKey(x => x.AdmID);
            Property(x => x.AdmID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.AdmDate);
            Ignore(x => x.AdmDocumentNumber);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnAdmonition_I")
                .Parameter(p => p.TypeDocument, "TypeDocument")
                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.CtmID, "CtmID")
                .Parameter(p => p.TypeAdmonition, "TypeAdmonition")
                .Parameter(p => p.AdmObservation, "AdmObservation")
                .Parameter(p => p.AdmReason, "AdmReason")
                .Parameter(p => p.AdmDateStart, "AdmDateStart")
                .Parameter(p => p.AdmDateFinish, "AdmDateFinish")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.PstUserID, "PstUserID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrUpdateID, "TypeLivelihood")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.HmnAdmonition_U")
                .Parameter(p => p.AdmID, "AdmID")
                .Parameter(p => p.TypeDocument, "TypeDocument")
                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.CtmID, "CtmID")
                .Parameter(p => p.TypeAdmonition, "TypeAdmonition")
                .Parameter(p => p.AdmObservation, "AdmObservation")
                .Parameter(p => p.AdmReason, "AdmReason")
                .Parameter(p => p.AdmDateStart, "AdmDateStart")
                .Parameter(p => p.AdmDateFinish, "AdmDateFinish")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.PstUserID, "PstUserID")
                .Parameter(p => p.UsrUpdateID, "TypeLivelihood")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")

                ));
        }
    }
}
