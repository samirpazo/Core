using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfLotProductionDetailConfiguration : EntityTypeConfiguration<PrfLotProductionDetail>
    {
        public PrfLotProductionDetailConfiguration() : this("dbo") { }
        public PrfLotProductionDetailConfiguration(string schema)
        {
            ToTable("PrfLotProductionDetailConfiguration", schema);
            HasKey(x => x.LpdID);
            Property(x => x.LpdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasRequired(b => b.LotProduction).WithMany(a => a.DetailsLotProduction).HasForeignKey(b => b.LprID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfLotProductionDetail_I")
                    .Parameter(p => p.LprID, "LprID")
                    //.Parameter(P => P.LpdID, "LpdID")
                    .Parameter(p => p.MarID, "MarID")
                    .Parameter(p => p.LpdStatus, "LpdStatus")
                   .Parameter(P => P.LpdNumberReferralGuide, "LpdNumberReferralGuide")
                    .Parameter(p => p.PrdID, "PrdID")
                    .Parameter(p => p.FagID, "FagID")
                    .Parameter(p => p.FltID, "FltID")
                    .Parameter(p => p.VrtID, "VrtID")
                    .Parameter(p => p.TypeCrop, "TypeCrop")

                )
            .Update(u =>
                    u.HasName("dbo.PrfLotProductionDetail_U")
                    .Parameter(P => P.LpdID, "LpdID")
                    .Parameter(p => p.LprID, "LprID")
                    .Parameter(p => p.MarID, "MarID")
                    .Parameter(p => p.LpdStatus, "LpdStatus")
                    .Parameter(P => P.SecStatus, "SecStatus")
                    .Parameter(p => p.PrdID, "PrdID")
                    .Parameter(p => p.FagID, "FagID")
                    .Parameter(p => p.FltID, "FltID")
                    .Parameter(p => p.VrtID, "VrtID")
                    .Parameter(p => p.TypeCrop, "TypeCrop")
                )
            );
        }
    }
}

