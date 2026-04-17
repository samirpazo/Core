using SunExpert.TechnicalAssistance.Domain;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal class TasTransportPriceRateConfiguration : EntityTypeConfiguration<TasTransportPriceRate>
    {
        public TasTransportPriceRateConfiguration() : this("dbo") { }

        public TasTransportPriceRateConfiguration(string schema)
        {
            ToTable("TasTransportPriceRate", schema);
            HasKey(x => x.TrrID);

            MapToStoredProcedures(x =>
            x.Insert(i => i.HasName("dbo.TasTransportPriceRate_I"))
            .Update(u => u.HasName("dbo.TasTransportPriceRate_U")));
        }
    }
}
