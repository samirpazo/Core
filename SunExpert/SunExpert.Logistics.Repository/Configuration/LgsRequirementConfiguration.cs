using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository
{
    public class LgsRequirementConfiguration : EntityTypeConfiguration<LgsRequirement>
    {

        public LgsRequirementConfiguration() : this("dbo") { }
        public LgsRequirementConfiguration(string schema)
        {
            ToTable("LgsRequirement", schema);
            HasKey(x => x.ReqID);
            Property(x => x.ReqID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.ReqDocumentNumber).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>

                i.HasName("dbo.LgsRequirement_I")

                // .Parameter(p => p.ReqDocumentNumber, "ReqDocumentNumber")
                .Parameter(p => p.TypeRequirement, "TypeRequirement")
                .Parameter(p => p.ReqDate, "ReqDate")
                .Parameter(p => p.CmpID, "CmpID")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.AreID, "AreID")
                .Parameter(p => p.ReqAuthorizationDate, "ReqAuthorizationDate")
                .Parameter(p => p.ReqCancelDate, "ReqCancelDate")
                .Parameter(p => p.ReqAttentionDate, "ReqAttentionDate")
                .Parameter(p => p.ReqCommitted, "ReqCommitted")
                .Parameter(p => p.ReqObservation, "ReqObservation")
                .Parameter(p => p.ReqStatus, "ReqStatus")

                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")

                )
            .Update(u =>
                u.HasName("dbo.LgsRequirement_U")
                .Parameter(p => p.ReqID, "ReqID")
              .Parameter(p => p.ReqDocumentNumber, "ReqDocumentNumber")
                .Parameter(p => p.TypeRequirement, "TypeRequirement")
                .Parameter(p => p.ReqDate, "ReqDate")
                .Parameter(p => p.CmpID, "CmpID")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.AreID, "AreID")
                .Parameter(p => p.ReqAuthorizationDate, "ReqAuthorizationDate")
                .Parameter(p => p.ReqCancelDate, "ReqCancelDate")
                .Parameter(p => p.ReqAttentionDate, "ReqAttentionDate")
                .Parameter(p => p.ReqCommitted, "ReqCommitted")
                .Parameter(p => p.ReqObservation, "ReqObservation")
                .Parameter(p => p.ReqStatus, "ReqStatus")

                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }

    }
}