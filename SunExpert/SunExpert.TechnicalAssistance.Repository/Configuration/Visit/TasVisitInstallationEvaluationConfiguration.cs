using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    public class TasVisitInstallationEvaluationConfiguration : EntityTypeConfiguration<TasVisitInstallationEvaluation>
    {
        public TasVisitInstallationEvaluationConfiguration() : this("dbo") { }
        public TasVisitInstallationEvaluationConfiguration(string schema)
        {
            ToTable("TasVisitInstallationEvaluation", schema);
            HasKey(x => x.IneID);
            Property(x => x.IneID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.TasVisit).WithMany(a => a.TasVisitInstallationEvaluations).HasForeignKey<int>(b => b.VstID);
            Ignore(x => x.SecCreate);
            // Ignore(x => x.SecUpdate);

        }
    }
}
