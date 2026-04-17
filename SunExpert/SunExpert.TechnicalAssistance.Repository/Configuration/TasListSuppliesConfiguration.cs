using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasListSuppliesConfiguration : EntityTypeConfiguration<TasListSupplies>
    {
        public TasListSuppliesConfiguration() : this("dbo") { }
        public TasListSuppliesConfiguration(string schema)
        {
            ToTable("TasListSupplies", schema);
            HasKey(x => x.LsID);
            Property(x => x.LsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            MapToStoredProcedures(x =>
            x.Insert(i => i.HasName("dbo.TasListSupplies_I"))
            .Update(u => u.HasName("dbo.TasListSupplies_U")));
        }
    }
}

