using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecApprovalLevelsConfiguration : EntityTypeConfiguration<SecApprovalLevels>
    {
        public SecApprovalLevelsConfiguration() : this("dbo") { }
        public SecApprovalLevelsConfiguration(string schema)
        {
            ToTable("SecApprovalLevels", schema);
            HasKey(x => x.AlvID);
            Property(x => x.AlvID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.SecApprovalLevels_I")
                .Parameter(p => p.AccID, "AccID")
                .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            .Update(u =>
                u.HasName("dbo.SecApprovalLevels_U")
                .Parameter(p => p.AlvID, "AlvID")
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
