using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.DinningHall.Domain.Entity;

namespace SunExpert.DinningHall.Repository
{
    public class LiquidationConfiguration : EntityTypeConfiguration<Liquidation>
    {
        public LiquidationConfiguration() : this("dbo") { }
        public LiquidationConfiguration(string schema)
        {
            ToTable("DghLiquidation", schema);
            HasKey(x => x.LqdID);
            Property(x => x.LqdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //   HasMany(e => e.SecOptionChild).WithOptional(e => e.SecOptionParent).HasForeignKey(e => e.OptParent);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.DghLiquidation_I")
                  .Parameter(p => p.DocEntrySAP, "DocEntrySAP")
                .Parameter(p => p.LqdBeginDate, "LqdBeginDate")
                .Parameter(p => p.LqdGlosa, "LqdGlosa")
                .Parameter(p => p.LqdEndDate, "LqdEndDate")
                .Parameter(p => p.LqdDiscountWorker, "LqdDiscountWorker")
                   .Parameter(p => p.LqdTotal, "LqdTotal")
                      .Parameter(p => p.TypeLiquidation, "TypeLiquidation")
                      .Parameter(p => p.LqdStatus, "LqdStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )

        );
        }
    }
}
