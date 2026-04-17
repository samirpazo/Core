using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;


namespace SunExpert.HumanResource.Repository
{
    public class HmnHouseholdAllowanceConfiguration : EntityTypeConfiguration<HmnHouseholdAllowance>
    {
        public HmnHouseholdAllowanceConfiguration() : this("dbo") { }
        public HmnHouseholdAllowanceConfiguration(string schema)
        {
            ToTable("HmnHouseholdAllowance", schema);
            HasKey(x => x.HacID);
            Property(x => x.HacID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);



            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.HacRegisterDate);
            Ignore(x => x.SecDate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnHouseholdAllowance_I")
                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.HacPayDate, "HacPayDate")
                .Parameter(p => p.HacChildrenQuantity, "HacChildrenQuantity")
                .Parameter(p => p.HacObservation, "HacObservation")
                .Parameter(p => p.HacException, "HacException")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.HmnHouseholdAllowance_U")
                .Parameter(p => p.HacID, "HacID")
                .Parameter(p => p.WkrID, "WkrID")
                .Parameter(p => p.HacPayDate, "HacPayDate")
                .Parameter(p => p.HacChildrenQuantity, "HacChildrenQuantity")
                .Parameter(p => p.HacObservation, "HacObservation")
                .Parameter(p => p.HacException, "HacException")
                .Parameter(p => p.UsrID, "UsrID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
