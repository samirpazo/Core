using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenCampaignConfiguration : EntityTypeConfiguration<GenCampaign>
    {
        public GenCampaignConfiguration() : this("dbo") { }
        public GenCampaignConfiguration(string schema)
        {
            ToTable("GenCampaign", schema);
            HasKey(x => x.CmpID);
            Property(x => x.CmpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenCampaign_I")
                .Parameter(p => p.CmpName, "CmpName")
                .Parameter(p => p.CmpBeginDate, "CmpBeginDate")
                .Parameter(p => p.CmpEndDate, "CmpEndDate")
                .Parameter(p => p.TypeCampaign, "TypeCampaign")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.GenCampaign_U")
                .Parameter(p => p.CmpID, "CmpID")
                .Parameter(p => p.CmpName, "CmpName")
                .Parameter(p => p.CmpBeginDate, "CmpBeginDate")
                .Parameter(p => p.CmpEndDate, "CmpEndDate")
                .Parameter(p => p.TypeCampaign, "TypeCampaign")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
