using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;

namespace SunExpert.TechnicalAssistance.Repository.Configuration.Visit
{
    public class TasVisitRecomendationObsConfiguration : EntityTypeConfiguration<TasVisitRecomendationObs>
    {
        public TasVisitRecomendationObsConfiguration() : this("dbo")
        {

        }

        public TasVisitRecomendationObsConfiguration(string schema)
        {
            ToTable("TasVisitRecomendationObs", schema);
            HasKey(x => x.RobID);
            Property(x => x.RobID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //Property(x => x.RobID).
            //IsModified
            Ignore(x => x.SecCreate);
            // Ignore(x => x.SecUpdate);

            //MapToStoredProcedures(x =>
            //  x.Insert(i => i.HasName("TasVisit_I"))
            //  .Update(u => u.HasName("TasVisit_U"))
            //  );
        }
    }
}
