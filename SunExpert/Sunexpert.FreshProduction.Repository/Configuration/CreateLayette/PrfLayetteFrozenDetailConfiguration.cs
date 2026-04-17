using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    public sealed class PrfLayetteFrozenDetailConfiguration : EntityTypeConfiguration<PrfLayetteFrozenDetail>
    {

        public PrfLayetteFrozenDetailConfiguration() : this("dbo") { }

        public PrfLayetteFrozenDetailConfiguration(string schema)
        {
            ToTable("PrfLayetteFrozenDetail", schema);
            HasKey(x => x.FrdID);
            Property(x => x.FrdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.PrfLayetteFrozen).WithMany(a => a.itemsDetail).HasForeignKey(b => b.FrzID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfLayetteFrozenDetail_I")
                )
            );

        }
    }
}
