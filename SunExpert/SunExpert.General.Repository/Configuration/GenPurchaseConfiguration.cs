using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository.Configuration
{
    public class GenPurchaseConfiguration : EntityTypeConfiguration<GenPurchase>
    {
        public GenPurchaseConfiguration() : this("dbo") { }
        public GenPurchaseConfiguration(string schema)
        {
            ToTable("GenGenSystemComponent", schema);
            HasKey(x => x.PcsID);
            Property(x => x.PcsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenPurchase_I")
                .Parameter(p => p.TypePurchase, "TypePurchase")
                .Parameter(p => p.PcsCardCode, "PcsCardCode")
                .Parameter(p => p.DocEntry, "DocEntry")
                .Parameter(p => p.PcsInvoice, "PcsInvoice")
                .Parameter(p => p.PcsReferralGuide, "PcsReferralGuide")
                .Parameter(p => p.PcsPryce, "PcsPryce")
                .Parameter(p => p.TypeCurrency, "TypeCurrency")
                .Parameter(p => p.PcsDateBegin, "PcsDateBegin")
                .Parameter(p => p.PcsDateEnd, "PcsDateEnd")
                .Parameter(p => p.PcsObservation, "PcsObservation")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.GenPurchase_U")
                .Parameter(p => p.PcsID, "PcsID")
                .Parameter(p => p.TypePurchase, "TypePurchase")
                .Parameter(p => p.PcsCardCode, "PcsCardCode")
                .Parameter(p => p.DocEntry, "DocEntry")
                .Parameter(p => p.PcsInvoice, "PcsInvoice")
                .Parameter(p => p.PcsReferralGuide, "PcsReferralGuide")
                .Parameter(p => p.PcsPryce, "PcsPryce")
                .Parameter(p => p.TypeCurrency, "TypeCurrency")
                .Parameter(p => p.PcsDateBegin, "PcsDateBegin")
                .Parameter(p => p.PcsDateEnd, "PcsDateEnd")
                .Parameter(p => p.PcsObservation, "PcsObservation")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
