using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public class HmnAccessRestrictionConfiguration : EntityTypeConfiguration<HmnAccessRestriction>
    {
        public HmnAccessRestrictionConfiguration() : this("dbo") { }
        public HmnAccessRestrictionConfiguration(string schema)
        {
            ToTable("HmnAccessRestriction", schema);
            HasKey(x => x.AraID);
            Property(x => x.AraID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnAccessRestriction_I")

                 //  .Parameter(p => p.AcsID, "AcsID")
                 .Parameter(p => p.AraBeginDate, "AraBeginDate")
                .Parameter(p => p.AraEndDate, "AraEndDate")
                .Parameter(p => p.AraReason, "AraReason")
                .Parameter(p => p.AraStatus, "AraStatus")
                .Parameter(p => p.AreID, "AreID")
                .Parameter(p => p.SecStatus, "SecStatus")

                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.HmnAccessRestriction_U")
                   .Parameter(p => p.AraID, "AraID")
                 .Parameter(p => p.AraBeginDate, "AraBeginDate")
                .Parameter(p => p.AraEndDate, "AraEndDate")
                .Parameter(p => p.AraReason, "AraReason")
                .Parameter(p => p.AraStatus, "AraStatus")
                .Parameter(p => p.AreID, "AreID")
                .Parameter(p => p.SecStatus, "SecStatus")

                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
                );
        }
    }
}
