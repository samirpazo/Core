using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecApprovalCircuitConfiguration : EntityTypeConfiguration<SecApprovalCircuit>
    {
        public SecApprovalCircuitConfiguration() : this("dbo") { }
        public SecApprovalCircuitConfiguration(string schema)
        {
            ToTable("SecApprovalCircuit", schema);
            HasKey(x => x.AccID);
            Property(x => x.AccID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.SecApprovalCircuit_I")
                .Parameter(p => p.AreID, "AreID")
                .Parameter(p => p.AccBeginDate, "AccBeginDate")
                .Parameter(p => p.AccEndDate, "AccEndDate")
                .Parameter(p => p.AccName, "AccName")
                .Parameter(p => p.TypeCircuit, "TypeCircuit")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            .Update(u =>
                u.HasName("dbo.SecApprovalCircuit_U")
                .Parameter(p => p.AccID, "AccID")
                .Parameter(p => p.AreID, "AreID")
                .Parameter(p => p.AccBeginDate, "AccBeginDate")
                .Parameter(p => p.AccEndDate, "AccEndDate")
                .Parameter(p => p.AccName, "AccName")
                .Parameter(p => p.TypeCircuit, "TypeCircuit")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
        );
        }
    }
}
