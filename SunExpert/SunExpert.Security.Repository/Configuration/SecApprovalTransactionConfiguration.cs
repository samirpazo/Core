using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecApprovalTransactionConfiguration : EntityTypeConfiguration<SecApprovalTransaction>
    {
        public SecApprovalTransactionConfiguration() : this("dbo") { }
        public SecApprovalTransactionConfiguration(string schema)
        {
            ToTable("SecApprovalTransaction", schema);
            HasKey(x => x.AtsID);
            Property(x => x.AtsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.SecApprovalTransaction_I")
                .Parameter(p => p.TypeApproval, "TypeApproval")
                .Parameter(p => p.AtsDateTransaction, "AtsDateTransaction")
                .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            .Update(u =>
                u.HasName("dbo.SecApprovalTransaction_U")
                .Parameter(p => p.AtsID, "AtsID")
                .Parameter(p => p.TypeApproval, "TypeApproval")
                .Parameter(p => p.AtsDateTransaction, "AtsDateTransaction")
                .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
        );
        }
    }
}
