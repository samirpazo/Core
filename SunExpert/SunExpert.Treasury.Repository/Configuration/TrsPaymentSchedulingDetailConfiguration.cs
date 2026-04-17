using System.Data.Entity.ModelConfiguration;
using Sunexpert.Treasury.Domain.Entity;

namespace Sunexpert.Treasury.Repository.Configuration
{
    public class TrsPaymentSchedulingDetailConfiguration : EntityTypeConfiguration<TrsPaymentSchedulingDetail>
    {

        public TrsPaymentSchedulingDetailConfiguration() : this("dbo")
        {

        }

        public TrsPaymentSchedulingDetailConfiguration(string schema)
        {
            ToTable("TrsPaymentSchedulingDetail", schema);
            HasKey(x => x.PsgDId);
            HasRequired(b => b.TrsPaymentScheduling).WithMany(a => a.itemsDetail).HasForeignKey(b => b.PsgId);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.TrsPaymentSchedulingDetail_I"))
                .Update(u => u.HasName("dbo.TrsPaymentSchedulingDetail_U"))
            );
        }
    }
}
