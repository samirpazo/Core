using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    public class TasVisitRecomendationHeadConfiguration : EntityTypeConfiguration<TasVisitRecomendationHead>
    {
        public TasVisitRecomendationHeadConfiguration() : this("") { }
        public TasVisitRecomendationHeadConfiguration(string schema)
        {
            ToTable("TasVisitRecomendationHead", schema);
            HasKey(x => x.RchID);
            Property(x => x.RchID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            // HasRequired(b => b.VisitRecomendationHead).WithMany(a => a.TasVisitRecomendations).HasForeignKey<int>(b => b.RchID);
            Ignore(x => x.SecCreate);            
        }
    }
}
