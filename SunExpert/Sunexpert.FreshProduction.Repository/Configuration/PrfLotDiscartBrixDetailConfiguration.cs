using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    public sealed class PrfLotDiscartBrixDetailConfiguration : EntityTypeConfiguration<PrfLotDiscartBrixDetail>
    {

        public PrfLotDiscartBrixDetailConfiguration() : this("dbo") { }


        public PrfLotDiscartBrixDetailConfiguration(string schem)
        {
            ToTable("PrfLotDiscartBrixDetail");
            HasKey(x => x.LbdID);
            Property(x => x.LbdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.PrfLotDiscartBrix).WithMany(b => b.PrfLotDiscartBrixDetails).HasForeignKey(b => b.LdbID);
            Property(x => x.LbdBrixValue).HasPrecision(14, 3);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfLotDiscartBrixDetail_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfLotDiscartBrixDetail_U")
                )

            );

        }

    }
}
