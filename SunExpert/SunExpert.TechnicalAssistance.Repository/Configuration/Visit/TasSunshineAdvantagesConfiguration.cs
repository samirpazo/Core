using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasSunshineAdvantagesConfiguration : EntityTypeConfiguration<TasSunshineAdvantages>
    {
        public TasSunshineAdvantagesConfiguration() : this("dbo") { }
        public TasSunshineAdvantagesConfiguration(string schema)
        {
            ToTable("TasSunshineAdvantages", schema);
            HasKey(x => x.SasID);

            MapToStoredProcedures(x =>
              x.Insert(i => i.HasName("TasSunshineAdvantages_I"))
              .Update(u => u.HasName("TasSunshineAdvantages_U"))
              );
        }
    }

}
