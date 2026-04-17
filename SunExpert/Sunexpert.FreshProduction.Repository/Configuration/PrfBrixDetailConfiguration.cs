using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfBrixDetailConfiguration : EntityTypeConfiguration<PrfBrixDetail>
    {
        public PrfBrixDetailConfiguration() : this("dbo") { }

        public PrfBrixDetailConfiguration(string schema)
        {
            ToTable("PrfBrixDetail", schema);
            HasKey(x => x.BrdID);
            Property(x => x.BrdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.DataBrix).WithMany(a => a.DataBrixDetail).HasForeignKey(b => b.BrxID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.PrfBrixDetail_I"))
                .Update(u => u.HasName("dbo.PrfBrixDetail_U"))
             );

        }

    }
}
