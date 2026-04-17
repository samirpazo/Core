using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasNegotiationCompaniesConfiguration : EntityTypeConfiguration<TasNegotiationCompanies>
    {
        public TasNegotiationCompaniesConfiguration() : this("dbo") { }
        public TasNegotiationCompaniesConfiguration(string schema)
        {
            ToTable("TasNegotiationCompanies", schema);
            HasKey(x => x.NcsID);

            MapToStoredProcedures(x =>
              x.Insert(i => i.HasName("TasNegotiationCompanies_I"))
              .Update(u => u.HasName("TasNegotiationCompanies_U"))
              );
        }
    }

}
