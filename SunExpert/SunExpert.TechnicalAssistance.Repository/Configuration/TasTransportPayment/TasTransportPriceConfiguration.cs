using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasTransportPriceConfiguration : EntityTypeConfiguration<TasTransportPrice>
    {
        public TasTransportPriceConfiguration() : this("dbo") { }

        public TasTransportPriceConfiguration(string schema)
        {
            ToTable("TasTransportPrice", schema);
            HasKey(x => x.TrpID);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                   i.HasName("dbo.TasTransportPrice_I")
               ).Update(u =>
                   u.HasName("dbo.TasTransportPrice_U")
               ));

        }
    }
}
