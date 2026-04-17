using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenLevelApprovalPositionConfiguration : EntityTypeConfiguration<GenLevelApprovalPosition>
    {
        public GenLevelApprovalPositionConfiguration() : this("dbo") { }
        public GenLevelApprovalPositionConfiguration(string schema)
        {
            ToTable("GenLevelApprovalPosition", schema);
            HasKey(x => x.LapID);
            Property(x => x.LapID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenLevelApprovalPosition_I")
                .Parameter(p => p.LvaID, "LvaID")
                .Parameter(p => p.PstID, "PstID")
            )
            .Update(u =>
                u.HasName("dbo.GenLevelApprovalPosition_U")
                .Parameter(p => p.LapID, "LapID")
                .Parameter(p => p.LvaID, "LvaID")
                .Parameter(p => p.PstID, "PstID")
                 .Parameter(p => p.SecStatus, "SecStatus")
            )
            );
        }
    }
}
