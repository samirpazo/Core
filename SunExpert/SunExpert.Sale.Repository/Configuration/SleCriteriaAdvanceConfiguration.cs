using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Sale.Domain;

namespace SunExpert.Sale.Repository
{
    internal sealed class SleCriteriaAdvanceConfiguration : EntityTypeConfiguration<SleCriteriaAdvance>
    {
        public SleCriteriaAdvanceConfiguration() : this("dbo") { }
        public SleCriteriaAdvanceConfiguration(string schema)
        {
            ToTable("SleCriteriaAdvanceConfiguration", schema);
            HasKey(x => x.CraID);
            Property(x => x.CraID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(
                    i => i.HasName("SleCriteriaAdvance_I")
                    )
                    .Update(u => u.HasName("SleCriteriaAdvance_U")
                    )
            );
        }
    }
}

