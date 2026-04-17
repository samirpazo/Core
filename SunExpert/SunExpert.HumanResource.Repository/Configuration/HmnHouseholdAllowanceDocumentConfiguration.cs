using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public class HmnHouseholdAllowanceDocumentConfiguration : EntityTypeConfiguration<HmnHouseholdAllowanceDocument>
    {
        public HmnHouseholdAllowanceDocumentConfiguration() : this("dbo") { }
        public HmnHouseholdAllowanceDocumentConfiguration(string schema)
        {
            ToTable("HmnHouseholdAllowanceDocument", schema);
            HasKey(x => x.HdcID);
            Property(x => x.HdcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.HdcDate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnHouseholdAllowanceDocument_I")
                .Parameter(p => p.HadID, "HadID")
                .Parameter(p => p.HdcLocation, "HdcLocation")
                .Parameter(p => p.HdcObservation, "HdcObservation")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.HmnHouseholdAllowanceDocument_U")
                .Parameter(p => p.HdcID, "HdcID")
                .Parameter(p => p.HadID, "HadID")
                .Parameter(p => p.HdcLocation, "HdcLocation")
                .Parameter(p => p.HdcObservation, "HdcObservation")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
