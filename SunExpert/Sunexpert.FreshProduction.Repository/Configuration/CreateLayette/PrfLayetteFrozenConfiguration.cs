using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    public sealed class PrfLayetteFrozenConfiguration : EntityTypeConfiguration<PrfLayetteFrozen>
    {
        public PrfLayetteFrozenConfiguration() : this("dbo") { }

        public PrfLayetteFrozenConfiguration(string schema)
        {
            ToTable("PrfLayetteFrozen", schema);
            HasKey(x => x.FrzID);
            Property(x => x.FrzID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfLayetteFrozen_I")
                )
            );

        }
    }
}
