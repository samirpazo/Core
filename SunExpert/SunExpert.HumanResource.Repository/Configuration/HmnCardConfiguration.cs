using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public class HmnCardConfiguration : EntityTypeConfiguration<HmnCard>
    {
        public HmnCardConfiguration() : this("dbo") { }
        public HmnCardConfiguration(string schema)
        {
            ToTable("HmnCard", schema);
            HasKey(x => x.CrdID);
            Property(x => x.CrdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.CrdCode).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnCard_I")
                 .Parameter(p => p.TypeCard, "TypeCard")
                 .Parameter(p => p.CrdDocumentNumber, "CrdDocumentNumber")
                .Parameter(p => p.CrdVersion, "CrdVersion")
                .Parameter(p => p.TypeCode, "TypeCode")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.CtmID, "CtmID")
                 .Parameter(p => p.UsrAssignmentID, "UsrAssignmentID")
                .Parameter(p => p.CrdAssignmentDate, "CrdAssignmentDate")
                .Parameter(p => p.CrdStatus, "CrdStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.HmnCard_U")
               .Parameter(p => p.CrdID, "CrdID")
                  .Parameter(p => p.CrdCode, "CrdCode")
                .Parameter(p => p.TypeCard, "TypeCard")
                .Parameter(p => p.CrdDocumentNumber, "CrdDocumentNumber")
                .Parameter(p => p.CrdVersion, "CrdVersion")
                .Parameter(p => p.TypeCode, "TypeCode")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.CtmID, "CtmID")
                .Parameter(p => p.UsrAssignmentID, "UsrAssignmentID")
                .Parameter(p => p.CrdAssignmentDate, "CrdAssignmentDate")
                .Parameter(p => p.CrdStatus, "CrdStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")));
        }
    }
}
