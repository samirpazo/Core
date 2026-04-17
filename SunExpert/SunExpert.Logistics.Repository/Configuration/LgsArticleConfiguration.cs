using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository.Configuration
{
    public class LgsArticleConfiguration : EntityTypeConfiguration<LgsArticleCategory>
    {
        public LgsArticleConfiguration() : this("dbo") { }
        public LgsArticleConfiguration(string schema)
        {
            ToTable("LgsArticleCategory", schema);
            HasKey(x => x.ArcID);
            Property(x => x.ArcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Computed);


        }
    }
}