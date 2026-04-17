using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasTransportPaymentConfiguration : EntityTypeConfiguration<TasTransportPayment>
    {

        public TasTransportPaymentConfiguration() : this("dbo") { }

        public TasTransportPaymentConfiguration(string schema)
        {
            ToTable("TasTransportPayment", schema);
            HasKey(x => x.PymID);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                   i.HasName("dbo.TasTransportPayment_I")
               ).Update(U => U.HasName("dbo.TasTransportPayment_U")));

        }
    }
}
