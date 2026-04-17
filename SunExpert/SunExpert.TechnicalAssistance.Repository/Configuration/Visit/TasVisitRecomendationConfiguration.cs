using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    public class TasVisitRecomendationConfiguration : EntityTypeConfiguration<TasVisitRecomendation>
    {
        public TasVisitRecomendationConfiguration() : this("dbo") { }
        public TasVisitRecomendationConfiguration(string schema)
        {
            ToTable("TasVisitRecomendation", schema);
            HasKey(x => x.RcmID);
            Property(x => x.RcmID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.VisitRecomendationHead).WithMany(a => a.TasVisitRecomendations).HasForeignKey<int>(b => b.RchID);
            Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);
           
        }
    }
}
