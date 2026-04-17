using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfLotProductionConfiguration : EntityTypeConfiguration<PrfLotProduction>
    {
        public PrfLotProductionConfiguration() : this("dbo") { }
        public PrfLotProductionConfiguration(string schema)
        {
            ToTable("PrfLotProduction", schema);
            HasKey(x => x.LprID);
            Property(x => x.LprID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            //insertar en tasvisitarticle
            HasMany(e => e.DetailsLotProduction).WithRequired(e => e.LotProduction);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfLotProduction_I")
                .Parameter(p => p.LprAlert, "LprAlert")
                .Parameter(p => p.LprGrossWeight, "LprGrossWeight")
                .Parameter(p => p.LprNetWeight, "LprNetWeight")
                .Parameter(p => p.LprTotalJava, "LprTotalJava")
                .Parameter(p => p.LprStatus, "LprStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.LotCode, "LotCode")
                           )
            .Update(u =>
                u.HasName("dbo.PrfLotProduction_U")
               .Parameter(p => p.LprAlert, "LprAlert")
                .Parameter(p => p.LprGrossWeight, "LprGrossWeight")
                .Parameter(p => p.LprNetWeight, "LprNetWeight")
                .Parameter(p => p.LprTotalJava, "LprTotalJava")
                .Parameter(p => p.LprStatus, "LprStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.LotCode, "LotCode")
               )
            );
        }
    }
}
