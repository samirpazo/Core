using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    public class PrfLotDiscartDamageConfiguration : EntityTypeConfiguration<PrfLotDiscartDamage>
    {

        public PrfLotDiscartDamageConfiguration() : this("dbo") { }

        public PrfLotDiscartDamageConfiguration(string schema)
        {

            ToTable("PrfLotDiscartDamage", schema);
            HasKey(x => x.LddID);
            HasRequired(b => b.PrfLotDiscartDamageHeader).WithMany(a => a.itemsDetails).HasForeignKey(b => b.LdhID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfLotDiscartDamage_I")
                )
                .Update(u =>
                    u.HasName("dbo.PrfLotDiscartDamage_U")
                )

            );

        }

    }
}
