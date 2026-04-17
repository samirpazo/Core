using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public class HmnHouseholdAllowanceDetailConfiguration : EntityTypeConfiguration<HmnHouseholdAllowanceDetail>
    {
        public HmnHouseholdAllowanceDetailConfiguration() : this("dbo") { }
        public HmnHouseholdAllowanceDetailConfiguration(string schema)
        {
            ToTable("HmnHouseholdAllowanceDetail", schema);
            HasKey(x => x.HadID);
            Property(x => x.HadID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            //AQUI LE FALTA AGREGAR LA RELACION
            HasRequired(b => b.HmnHouseholdAllowance)
                 .WithMany(a => a.HmnHouseholdAllowanceDetail)
                  .HasForeignKey<int>(b => b.HacID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.HadRegisterDate);
            Ignore(x => x.HadApprovalDate);
            Ignore(x => x.UsrApprovalID);
            Ignore(x => x.UsrID);
            Ignore(x => x.SecDate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnHouseholdAllowanceDetail_I")
                .Parameter(p => p.HacID, "HacID")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.TypeRelation, "TypeRelation")
                .Parameter(p => p.HadHaveDocument, "HadHaveDocument")
                .Parameter(p => p.HadObservation, "HadObservation")
                .Parameter(p => p.HadException, "HadException")
                .Parameter(p => p.HadObservationApproval, "HadObservationApproval")
                .Parameter(p => p.HadStatus, "HadStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.HmnHouseholdAllowanceDetail_U")
                .Parameter(p => p.HadID, "HadID")
                .Parameter(p => p.HacID, "HacID")
                .Parameter(p => p.NtpID, "NtpID")
                .Parameter(p => p.TypeRelation, "TypeRelation")
                .Parameter(p => p.HadHaveDocument, "HadHaveDocument")
                .Parameter(p => p.HadObservation, "HadObservation")
                .Parameter(p => p.HadException, "HadException")
                .Parameter(p => p.HadObservationApproval, "HadObservationApproval")
                .Parameter(p => p.HadStatus, "HadStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")));
        }
    }
}
