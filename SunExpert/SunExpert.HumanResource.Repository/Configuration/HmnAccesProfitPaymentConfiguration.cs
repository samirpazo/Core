using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public class HmnAccesProfitPaymentConfiguration : EntityTypeConfiguration<HmnAccessProfitPayment>
    {
        public HmnAccesProfitPaymentConfiguration() : this("dbo") { }
        public HmnAccesProfitPaymentConfiguration(string schema)
        {
            ToTable("HmnAccessProfitPayment", schema);
            HasKey(x => x.AcsID);
            Property(x => x.AcsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.MngAccessProfitPayment_I")

                 //  .Parameter(p => p.AcsID, "AcsID")
                 .Parameter(p => p.AppStand, "AppStand")
                .Parameter(p => p.AppPayFile, "AppPayFile")
                .Parameter(p => p.AppPaycheck, "AppPaycheck")
                .Parameter(p => p.AppDocumentNumber, "AppDocumentNumber")
                .Parameter(p => p.AppDate, "AppDate")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.AppStatus, "AppStatus")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.MngAccessProfitPayment_U")
                   .Parameter(p => p.AcsID, "AcsID")
                 .Parameter(p => p.AppStand, "AppStand")
                .Parameter(p => p.AppPayFile, "AppPayFile")
                .Parameter(p => p.AppPaycheck, "AppPaycheck")
                .Parameter(p => p.AppDocumentNumber, "AppDocumentNumber")
                .Parameter(p => p.AppDate, "AppDate")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.AppStatus, "AppStatus")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
                );
        }
    }
}
