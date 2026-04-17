using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Sale.Domain;

namespace SunExpert.Sale.Repository
{
    internal sealed class SleCriteriaCollectionConfiguration : EntityTypeConfiguration<SleCriteriaCollection>
    {
        public SleCriteriaCollectionConfiguration() : this("dbo") { }
        public SleCriteriaCollectionConfiguration(string schema)
        {
            ToTable("SleCriteriaCollectionConfiguration", schema);
            HasKey(x => x.CrcID);
            Property(x => x.CrcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(
                    i => i.HasName("SleCriteriaCollection_I")
                    )
                    .Update(u => u.HasName("SleCriteriaCollection_U")
                    )
            );
        }
    }
}


