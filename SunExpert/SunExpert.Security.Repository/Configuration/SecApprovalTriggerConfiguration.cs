using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecApprovalTriggerConfiguration : EntityTypeConfiguration<SecApprovalTrigger>
    {
        public SecApprovalTriggerConfiguration() : this("dbo") { }
        public SecApprovalTriggerConfiguration(string schema)
        {
            ToTable("SecApprovalTrigger", schema);
            HasKey(x => x.AtgID);
            Property(x => x.AtgID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.SecApprovalTrigger_I")
                .Parameter(p => p.AccID, "AccID")
                .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            .Update(u =>
                u.HasName("dbo.SecApprovalTrigger_U")
                .Parameter(p => p.AccID, "AtgID")
                .Parameter(p => p.AccID, "AccID")
                .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
        );
        }
    }

}
