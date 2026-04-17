using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenLevelApprovalConfiguration : EntityTypeConfiguration<GenLevelApproval>
    {
        public GenLevelApprovalConfiguration() : this("dbo") { }
        public GenLevelApprovalConfiguration(string schema)
        {
            ToTable("GenLevelApproval", schema);
            HasKey(x => x.LvaID);
            Property(x => x.LvaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenLevelApproval_I")
                .Parameter(p => p.TypeApprovalCircuit, "TypeApprovalCircuit")
                .Parameter(p => p.LvaName, "LvaName")
            )
            .Update(u =>
                u.HasName("dbo.GenLevelApproval_U")
                .Parameter(p => p.LvaID, "LvaID")
                .Parameter(p => p.LvaName, "LvaName")
                .Parameter(p => p.LvaOrder, "LvaOrder")
                 .Parameter(p => p.SecStatus, "SecStatus")
            )
            );
        }


    }
}
