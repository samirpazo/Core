using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;

namespace SunExpert.TechnicalAssistance.Repository.Configuration.Visit
{
    internal sealed class TasVisitPerformedActivitiesConfiguration : EntityTypeConfiguration<TasVisitPerformedActivities>
    {
        public TasVisitPerformedActivitiesConfiguration() : this("dbo") { }
        public TasVisitPerformedActivitiesConfiguration(string schema)
        {
            ToTable("TasVisitPerformedActivities", schema);
            HasKey(x => x.PacID);
            Property(x => x.PacID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.TasVisit).WithMany(a => a.TasVisitPerformedActivities).HasForeignKey<int>(b => b.VstID);
            Ignore(x => x.SecCreate);
            // Ignore(x => x.SecUpdate);

        }
    }
}
