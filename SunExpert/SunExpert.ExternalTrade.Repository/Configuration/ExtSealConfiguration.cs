using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.Repository
{
    internal sealed class ExtSealConfiguration : EntityTypeConfiguration<ExtSeal>
    {
        public ExtSealConfiguration() : this("dbo") { }
        public ExtSealConfiguration(string schema)
        {
            ToTable("ExtSeal", schema);
            HasKey(x => x.SalID);
            Property(x => x.SalID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x => x.Insert(i => i.HasName("dbo.ExtSeal_I")
            )
            .Update(u => u.HasName("dbo.ExtSeal_U"))
            );
        }
    }
}
