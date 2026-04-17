using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;

namespace SunExpert.TechnicalAssistance.Repository.Configuration.Visit
{
    internal sealed class TasVisitActivityCulturalConfiguration : EntityTypeConfiguration<TasVisitActivityCultural>
    {
        public TasVisitActivityCulturalConfiguration() : this("dbo") { }
        public TasVisitActivityCulturalConfiguration(string schema)
        {
            ToTable("TasVisitActivityCultural", schema);
            HasKey(x => x.AcuID);
            Property(x => x.AcuID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.TasVisit).WithMany(a => a.TasVisitActivityCulturals).HasForeignKey<int>(b => b.VstID);
            Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

        }
    }
}
