using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasOpportunitiesForImprovementConfiguration : EntityTypeConfiguration<TasOpportunitiesForImprovement>
    {
        public TasOpportunitiesForImprovementConfiguration() : this("dbo") { }
        public TasOpportunitiesForImprovementConfiguration(string schema)
        {
            ToTable("TasOpportunitiesForImprovement", schema);
            HasKey(x => x.OftID);

            MapToStoredProcedures(x =>
              x.Insert(i => i.HasName("TasOpportunitiesForImprovement_I"))
              .Update(u => u.HasName("TasOpportunitiesForImprovement_U"))
              );
        }
    }

}
