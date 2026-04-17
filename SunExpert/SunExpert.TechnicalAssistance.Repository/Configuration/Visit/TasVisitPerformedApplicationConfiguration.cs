using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;

namespace SunExpert.TechnicalAssistance.Repository.Configuration.Visit
{
    internal sealed class TasVisitPerformedApplicationConfiguration : EntityTypeConfiguration<TasVisitPerformedApplication>
    {
        public TasVisitPerformedApplicationConfiguration() : this("dbo") { }
        public TasVisitPerformedApplicationConfiguration(string schema)
        {
            ToTable("TasVisitPerformedApplication", schema);
            HasKey(x => x.PapID);
            Property(x => x.PapID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.TasVisit).WithMany(a => a.TasVisitPerformedApplications).HasForeignKey<int>(b => (int)b.VstID);
            Ignore(x => x.SecCreate);
            // Ignore(x => x.SecUpdate);
        }
    }
}
