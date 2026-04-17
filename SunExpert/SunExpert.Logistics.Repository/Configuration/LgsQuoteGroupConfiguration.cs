using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository.Configuration
{
    public class LgsQuoteGroupConfiguration : EntityTypeConfiguration<LgsQuoteGroup>
    {
        public LgsQuoteGroupConfiguration() : this("dbo") { }
        public LgsQuoteGroupConfiguration(string schema)
        {
            ToTable("LgsQuoteGroup", schema);
            HasKey(x => x.GrqID);
            Property(x => x.GrqID).IsRequired();
            Property(x => x.GrqID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            // Ignore(x => x.SecCreate);
            // Ignore(x => x.SecUpdate);

        }

    }
}