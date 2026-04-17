using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;

namespace SunExpert.TechnicalAssistance.Repository.Configuration.Visit
{
    internal sealed class TasVisitStagePhenologicalConfiguration : EntityTypeConfiguration<TasVisitStagePhenological>
    {
        public TasVisitStagePhenologicalConfiguration() : this("dbo") { }
        public TasVisitStagePhenologicalConfiguration(string schema)
        {
            ToTable("TasVisitStagePhenological", schema);
            HasKey(x => x.StpID);
            Property(x => x.StpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.TasVisit).WithMany(a => a.TasVisitStagePhenologicals).HasForeignKey<int>(b => b.VstID);
            Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

        }

    }
}
