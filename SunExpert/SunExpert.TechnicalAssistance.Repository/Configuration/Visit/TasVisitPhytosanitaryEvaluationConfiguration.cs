using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;

namespace SunExpert.TechnicalAssistance.Repository.Configuration.Visit
{
    internal sealed class TasVisitPhytosanitaryEvaluationConfiguration : EntityTypeConfiguration<TasVisitPhytosanitaryEvaluation>
    {
        public TasVisitPhytosanitaryEvaluationConfiguration() : this("dbo") { }
        public TasVisitPhytosanitaryEvaluationConfiguration(string schema)
        {
            ToTable("TasVisitPhytosanitaryEvaluation", schema);
            HasKey(x => x.PheID);
            Property(x => x.PheID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.TasVisit).WithMany(a => a.TasVisitPhytosanitaryEvaluations).HasForeignKey<int>(b => (int)b.VstID);
            Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);
            //Ignore(x => x.UsrUpdateID);

        }
    }
}
