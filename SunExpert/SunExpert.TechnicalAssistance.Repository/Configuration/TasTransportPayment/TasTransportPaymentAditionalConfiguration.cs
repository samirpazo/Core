using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasTransportPaymentAditionalConfiguration : EntityTypeConfiguration<TasTransportPaymentAditional>
    {
        public TasTransportPaymentAditionalConfiguration() : this("dbo") { }

        public TasTransportPaymentAditionalConfiguration(string schema)
        {
            ToTable("TasTransportPaymentAditional");
            HasKey(x => x.TrcID);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                   i.HasName("dbo.TasTransportPaymentAditional_I")
               ).Update(u => u.HasName("dbo.TasTransportPaymentAditional_U")));

        }
    }
}
