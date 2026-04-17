using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    public class PrfLotDiscartDamageHeaderConfiguration : EntityTypeConfiguration<PrfLotDiscartDamageHeader>
    {
        public PrfLotDiscartDamageHeaderConfiguration() : this("dbo") { }

        public PrfLotDiscartDamageHeaderConfiguration(string schema)
        {

            ToTable("PrfLotDiscartDamageHeader", schema);
            HasKey(x => x.LdhID);
            Property(X => X.LdhWeightAverageJaba).HasPrecision(14, 6);
            Property(X => X.LdhWeightExportable).HasPrecision(14, 6);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfLotDiscartDamageHeader_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfLotDiscartDamageHeader_U")
                )

            );

        }
    }
}
