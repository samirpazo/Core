using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public class HmnOrganizationLevelConfiguration : EntityTypeConfiguration<HmnOrganizationLevel>
    {

        public HmnOrganizationLevelConfiguration() : this("dbo") { }
        public HmnOrganizationLevelConfiguration(string schema)
        {
            ToTable("GenCampaign", schema);
            HasKey(x => x.OrgID);
            Property(x => x.OrgID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnOrganizationLevel_I")
                .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.PstParentID, "PstParentID")
                .Parameter(p => p.OrgIsAsistent, "OrgIsAsistent")
                .Parameter(p => p.OrgJump, "OrgJump")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.HmnOrganizationLevel_U")
                .Parameter(p => p.OrgID, "OrgID")
                .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.PstParentID, "PstParentID")
                .Parameter(p => p.OrgIsAsistent, "OrgIsAsistent")
                .Parameter(p => p.OrgJump, "OrgJump")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
