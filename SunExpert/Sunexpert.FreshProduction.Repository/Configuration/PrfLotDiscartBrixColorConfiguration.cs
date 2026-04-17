using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    public sealed class PrfLotDiscartBrixColorConfiguration : EntityTypeConfiguration<PrfLotDiscartBrixColor>
    {

        public PrfLotDiscartBrixColorConfiguration() : this("dbo") { }

        public PrfLotDiscartBrixColorConfiguration(string schem)
        {
            ToTable("PrfLotDiscartBrixColor");
            HasKey(x => x.LbcID);
            Property(x => x.LbcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.PrfLotDiscartBrix).WithMany(b => b.PrfLotDiscartBrixColors).HasForeignKey(b => b.LdbID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfLotDiscartBrixColor_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfLotDiscartBrixColor_U")
                )

            );

        }

    }
}
