using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    public sealed class PrfLotDiscartBrixConfiguration : EntityTypeConfiguration<PrfLotDiscartBrix>
    {

        public PrfLotDiscartBrixConfiguration() : this("dbo") { }


        public PrfLotDiscartBrixConfiguration(string schema)
        {
            ToTable("PrfLotDiscartBrix");
            HasKey(x => x.LdbID);
            Property(x => x.LdbID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.LdbWeight).HasPrecision(14, 3);
            Property(x => x.LdbMatureDiscart).HasPrecision(14, 3);
            Property(x => x.LdbColor).HasPrecision(14, 3);
            Property(x => x.LdbOverweight).HasPrecision(14, 3);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.LdbBrixMin);
            Ignore(x => x.LdbBrixMax);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfLotDiscartBrix_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfLotDiscartBrix_U")
                )

            );

        }
    }
}
