using System.Data.Entity.ModelConfiguration;
using Sunexpert.Treasury.Domain.Entity;

namespace Sunexpert.Treasury.Repository.Configuration
{
    public class TrsPaymentSchedulingConfiguration : EntityTypeConfiguration<TrsPaymentScheduling>
    {

        public TrsPaymentSchedulingConfiguration() : this("dbo")
        {

        }

        public TrsPaymentSchedulingConfiguration(string schema)
        {
            ToTable("TrsPaymentScheduling", schema);
            HasKey(x => x.PsgId);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.TrsPaymentScheduling_I"))
                .Update(u => u.HasName("dbo.TrsPaymentScheduling_U"))
            );
        }
    }
}
