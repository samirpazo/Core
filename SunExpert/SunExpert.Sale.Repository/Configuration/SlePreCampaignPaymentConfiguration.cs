using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Sale.Domain.Entity;

namespace SunExpert.Sale.Repository
{
    internal sealed class SlePreCampaignPaymentConfiguration : EntityTypeConfiguration<SlePreCampaignPayment>
    {
        public SlePreCampaignPaymentConfiguration() : this("dbo") { }

        public SlePreCampaignPaymentConfiguration(string schema)
        {

            ToTable("SlePreCampaignPayment", schema);
            HasKey(x => x.PcpID);
            Property(x => x.PcpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(
                    i => i.HasName("SlePreCampaignPayment_I")
                    )
                    .Update(u => u.HasName("SlePreCampaignPayment_U"))
            );

        }
    }
}
