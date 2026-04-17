using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public class HmnAccessSchedulingConfiguration : EntityTypeConfiguration<HmnAccessScheduling>
    {
        public HmnAccessSchedulingConfiguration() : this("dbo") { }
        public HmnAccessSchedulingConfiguration(string schema)
        {
            ToTable("HmnAccessScheduling", schema);
            HasKey(x => x.AcsID);
            Property(x => x.AcsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnAccessScheduling_I")

                .Parameter(p => p.NtpID, "NtpID")
                 .Parameter(p => p.PrsDocumentNumber, "PrsDocumentNumber")
                .Parameter(p => p.AcsDate, "AcsDate")
                .Parameter(p => p.TypeSchedule, "TypeSchedule")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.HmnAccessScheduling_U")
               .Parameter(p => p.AcsID, "AcsID")

                .Parameter(p => p.NtpID, "NtpID")
                 .Parameter(p => p.PrsDocumentNumber, "PrsDocumentNumber")
                .Parameter(p => p.AcsDate, "AcsDate")
                .Parameter(p => p.TypeSchedule, "TypeSchedule")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
                );
        }
    }
}
