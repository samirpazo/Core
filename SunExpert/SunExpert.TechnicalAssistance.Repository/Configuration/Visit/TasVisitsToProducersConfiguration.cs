using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasVisitsToProducersConfiguration : EntityTypeConfiguration<TasVisitsToProducers>
    {
        public TasVisitsToProducersConfiguration() : this("dbo") { }
        public TasVisitsToProducersConfiguration(string schema)
        {
            ToTable("TasVisitsToProducers", schema);
            HasKey(x => x.VtpID);

            MapToStoredProcedures(x =>
              x.Insert(i => i.HasName("TasVisitsToProducers_I"))
              .Update(u => u.HasName("TasVisitsToProducers_U"))
              );
        }
    }

}
