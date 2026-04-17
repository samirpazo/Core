using SunExpert.TechnicalAssistance.Domain;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasTransportPaymentRecordConfiguration : EntityTypeConfiguration<TasTransportPaymentRecord>
    {
        public TasTransportPaymentRecordConfiguration() : this("dbo") { }

        public TasTransportPaymentRecordConfiguration(string schema)
        {
            ToTable("TasTransportPaymentRecord", schema);
            HasKey(x => x.PymID);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                   i.HasName("dbo.TasTransportPaymentRecord_I")
               ).Update(u =>
                   u.HasName("dbo.TasTransportPaymentRecord_U")
               ));

        }
    }
}
