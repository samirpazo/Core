using SunExpert.TechnicalAssistance.Domain;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal class TasConfigurationPriceTransportConfiguration : EntityTypeConfiguration<TasConfigurationPriceTransport>
    {
        public TasConfigurationPriceTransportConfiguration() : this("dbo") { }

        public TasConfigurationPriceTransportConfiguration(string schema)
        {
            ToTable("TasConfigurationPriceTransport", schema);
            HasKey(x => x.TcpID);

            MapToStoredProcedures(x => 
            x.Insert(i => i.HasName("dbo.TasConfigurationPriceTransport_I"))
            .Update(u => u.HasName("dbo.TasConfigurationPriceTransport_U")));
        }
    }
}
