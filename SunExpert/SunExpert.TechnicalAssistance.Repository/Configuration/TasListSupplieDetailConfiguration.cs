using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    public class TasListSupplieDetailConfiguration : EntityTypeConfiguration<TasListSupplieDetail>
    {
        public TasListSupplieDetailConfiguration() : this("dbo") { }
        public TasListSupplieDetailConfiguration(string schema)
        {
            ToTable("TasListSupplieDetail", schema);
            HasKey(x => x.DspID);
            Property(x => x.DspID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            MapToStoredProcedures(x =>
            x.Insert(i => i.HasName("dbo.TasListSupplieDetail_I"))
            .Update(u => u.HasName("dbo.TasListSupplieDetail_U")));
        }
    }
}
