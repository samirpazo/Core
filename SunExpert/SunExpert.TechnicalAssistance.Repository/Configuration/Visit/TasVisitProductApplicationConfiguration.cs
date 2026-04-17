using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;

namespace SunExpert.TechnicalAssistance.Repository.Configuration.Visit
{
    internal sealed class TasVisitProductApplicationConfiguration : EntityTypeConfiguration<TasVisitProductApplication>
    {
        public TasVisitProductApplicationConfiguration() : this("dbo") { }
        public TasVisitProductApplicationConfiguration(string schema)
        {
            ToTable("TasVisitProductApplication", schema);
            HasKey(x => x.PpaID);
            Property(x => x.PpaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.TasVisitPerformedApplication).WithMany(a => a.TasVisitProductApplications).HasForeignKey<int>(b => b.PapID);
            Property(x => x.PpaDose).HasPrecision(18, 4);
            Property(x => x.AmountTotal).HasPrecision(18, 4);
            Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

        }
    }
}
