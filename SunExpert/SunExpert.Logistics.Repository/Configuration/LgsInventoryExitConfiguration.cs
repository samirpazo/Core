using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository.Configuration
{
    public class LgsInventoryExitConfiguration : EntityTypeConfiguration<LgsInventoryExit>
    {
        public LgsInventoryExitConfiguration() : this("dbo") { }
        public LgsInventoryExitConfiguration(string schema)
        {
            ToTable("LgsInventoryExit", schema);
            HasKey(x => x.IexID);
            Property(x => x.IexID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>

                i.HasName("dbo.LgsInventoryExit_I")
            .Parameter(p => p.IexDate, "IexDate")
            .Parameter(p => p.NtpCollectedID, "NtpCollectedID")
             .Parameter(p => p.NtpDispatchedID, "NtpDispatchedID")
              .Parameter(p => p.IexPathFile, "IexPathFile")
            .Parameter(p => p.IexCodeExternal, "IexCodeExternal")
            .Parameter(p => p.IexCommentary, "IexCommentary")
            .Parameter(p => p.IexGloss, "IexGloss")
            .Parameter(p => p.IexStatus, "IexStatus")
              .Parameter(p => p.SecStatus, "SecStatus")
              .Parameter(p => p.UsrCreateID, "UsrCreateID")
              .Parameter(p => p.UsrUpdateID, "UsrUpdateID")

                ));

        }

    }
}