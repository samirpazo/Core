using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfLotProductionDiscartConfiguration : EntityTypeConfiguration<PrfLotProductionDiscart>
    {
        public PrfLotProductionDiscartConfiguration() : this("dbo") { }
        public PrfLotProductionDiscartConfiguration(string schema)
        {
            ToTable("PrfLotProductionDiscart", schema);
            HasKey(x => x.DisLprID);
            Property(x => x.DisLprID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //insertar en detalle de descarte
            // HasMany(e => e.DetailDiscart).WithRequired(e => e.LotProductionDiscart);

            // Ignore(x => x.UsrUpdateID);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.SecCreate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfLotProductionDiscart_I")
            /* .Parameter(p => p.DisWeightExp, "DisWeightExp")
             .Parameter(p => p.DisWeigthDiscart, "DisWeigthDiscart")
             .Parameter(p => p.SecStatus, "SecStatus")
             .Parameter(p => p.DisSampleSize, "DisSampleSize")
             .Parameter(p => p.DisNetWeight, "DisNetWeight")
             .Parameter(p => p.RcfID, "RcfID")
             .Parameter(p => p.UsrCreateID, "UsrCreateID")*/

            )
            .Update(u =>
                u.HasName("dbo.PrfLotProductionDiscart_U")
               /* .Parameter(p => p.DisLprID, "DisLprID")
                .Parameter(p => p.DisWeightExp, "DisWeightExp")
                .Parameter(p => p.DisWeigthDiscart, "DisWeigthDiscart")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.DisSampleSize, "DisSampleSize")
                .Parameter(p => p.DisNetWeight, "DisNetWeight")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.RcfID, "RcfID")*/
               )
            );
        }
    }
}