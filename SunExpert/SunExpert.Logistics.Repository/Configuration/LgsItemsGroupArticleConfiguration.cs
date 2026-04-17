using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository
{
    public class LgsItemsGroupArticleConfiguration : EntityTypeConfiguration<LgsItemsGroupArticle>
    {
        public LgsItemsGroupArticleConfiguration() : this("dbo") { }

        public LgsItemsGroupArticleConfiguration(string schema)
        {
            ToTable("LgsItemsGroupArticle", schema);
            HasKey(x => x.IgaID);
            Property(x => x.IgaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("LgsItemsGroupArticle_I"))
                .Update(u => u.HasName("LgsItemsGroupArticle_U"))
            );
        }
    }
}

