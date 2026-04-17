using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Sale.Domain.Entity;

namespace SunExpert.Sale.Repository
{
    internal sealed class SleBillingConfiguration : EntityTypeConfiguration<SleBilling>
    {
        public SleBillingConfiguration() : this("dbo") { }
        public SleBillingConfiguration(string schema)
        {
            ToTable("SleBilling", schema);
            HasKey(x => x.BilID);
            Property(x => x.BilID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.BilRealAdvanceAmount).HasPrecision(14, 3);
            Property(x => x.BilRealResidueAmount).HasPrecision(14, 3);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.BilOv);
            Ignore(x => x.BilBillingDate);
            Ignore(x => x.BilTotal);
            Ignore(x => x.BilProjectedAdvanceDate);
            Ignore(x => x.BilProjectedAdvanceAmount);
            Ignore(x => x.BilProjectedResidueDate);
            Ignore(x => x.BilProjectedResidueAmount);
            Ignore(x => x.BilStatusAdvance);
            Ignore(x => x.BilStatusResidue);
            Ignore(x => x.TypeBoarding);
            Ignore(x => x.BilContainer);
            Ignore(x => x.TypeTransportLine);
            Ignore(x => x.BilShip);
            Ignore(x => x.BillProjectedSettlementDate);
            Ignore(x => x.BilProjectedPreCampaignDate);
            Ignore(x => x.BilProjectedOtherIncomeDate);


            MapToStoredProcedures(x =>
                x.Update(u => u.HasName("SleBilling_U")
                    )
            );
        }
    }
}
