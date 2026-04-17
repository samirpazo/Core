using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasTransportParametersConfiguration : EntityTypeConfiguration<TasTransportParameters>
    {
        public TasTransportParametersConfiguration() : this("dbo") { }

        public TasTransportParametersConfiguration(string schema)
        {
            ToTable("TasTransportParameters", schema);
            HasKey(x => x.TspID);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                   i.HasName("dbo.TasTransportParameters_I")

               ).Update(u =>
                   u.HasName("dbo.TasTransportParameters_U")
               ));
        }
    }
}
