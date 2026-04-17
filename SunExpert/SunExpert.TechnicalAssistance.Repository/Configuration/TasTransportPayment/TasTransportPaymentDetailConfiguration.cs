using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasTransportPaymentDetailConfiguration : EntityTypeConfiguration<TasTransportPaymentDetail>
    {
        public TasTransportPaymentDetailConfiguration() : this("dbo") { }

        public TasTransportPaymentDetailConfiguration(string schema)
        {
            ToTable("TasTransportPaymentDetail", schema);
            HasKey(x => x.TrcID);
            HasRequired(b => b.TasTransportPayment).WithMany(a => a.Detail).HasForeignKey(b => b.PymID);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                   i.HasName("dbo.TasTransportPaymentDetail_I")
               ).Update(u => u.HasName("dbo.TasTransportPaymentDetail_U")));

        }
    }
}
