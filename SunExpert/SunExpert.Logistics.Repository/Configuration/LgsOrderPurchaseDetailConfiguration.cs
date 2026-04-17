using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain;

namespace SunExpert.Logistics.Repository
{
    public class LgsOrderPurchaseDetailConfiguration : EntityTypeConfiguration<LgsOrderPurchaseDetail>
    {
        public LgsOrderPurchaseDetailConfiguration() : this("dbo") { }
        public LgsOrderPurchaseDetailConfiguration(string schema)
        {
            ToTable("LgsOrderPurchaseDetail", schema);
            HasKey(x => x.OddID);
            Property(x => x.OddID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //HasRequired(b => b.Order).WithMany(a => a.Detail).HasForeignKey<int>(b => (int)b.OrdID);
            HasRequired(b => b.Order).WithMany(a => a.Detail).HasForeignKey(b => b.OrdID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            Property(x => x.OddQuantity).HasPrecision(19, 6);
            Property(x => x.OddUnitPrice).HasPrecision(19, 6);
            Property(x => x.OddAmount).HasPrecision(19, 6);
            Property(x => x.OddDiscountPercentage).HasPrecision(19, 6);
            Property(x => x.OddDiscount).HasPrecision(19, 6);
            Property(x => x.OddTaxAmount).HasPrecision(19, 6);
            Property(x => x.OddTaxPercentage).HasPrecision(19, 6);
            Property(x => x.OrdExchangeRateCurrency).HasPrecision(19, 6);
            Property(x => x.OddRate).HasPrecision(19, 6);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.LgsOrderPurchaseDetail_I")
                .Parameter(p => p.ReqID, "ReqID")
                .Parameter(p => p.OrdID, "OrdID")
                .Parameter(p => p.BslID, "BslID")
              .Parameter(p => p.CceID, "CceID")
                .Parameter(p => p.ArtCode, "ArtCode")
                .Parameter(p => p.OddQuantity, "OddQuantity")
                .Parameter(p => p.OddUnitPrice, "OddUnitPrice")
                .Parameter(p => p.OddAmount, "OddAmount")
                .Parameter(p => p.UnitMeasurement, "UnitMeasurement")
                .Parameter(p => p.OddDiscountPercentage, "OddDiscountPercentage")
                .Parameter(p => p.OddDiscount, "OddDiscount")
                .Parameter(p => p.TaxCode, "TaxCode")
                .Parameter(p => p.DerNumLine, "DerNumLine")
                .Parameter(p => p.OddDescription, "OddDescription")
                .Parameter(p => p.OddTaxAmount, "OddTaxAmount")
                .Parameter(p => p.OddTaxPercentage, "OddTaxPercentage")
                .Parameter(p => p.OrdExchangeRateCurrency, "OrdExchangeRateCurrency")
                .Parameter(p => p.TypeCost, "TypeCost")
                .Parameter(p => p.OddDate, "OddDate")
                .Parameter(p => p.SitCode, "SitCode")
                .Parameter(p => p.TypeCurrency, "TypeCurrency")
                .Parameter(p => p.WhsCode, "WhsCode")
                .Parameter(p => p.ComID, "ComID")
                .Parameter(p => p.SisCode, "SisCode")
                .Parameter(p => p.PrjCode, "PrjCode")
                .Parameter(p => p.OddObservation, "OddObservation")
                .Parameter(p => p.OddAccount, "OddAccount")
                .Parameter(p => p.OddStatus, "OddStatus")
                .Parameter(p => p.OddRate, "OddRate")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.DerID, "DerID")

                )
            .Update(u =>
                u.HasName("dbo.LgsOrderPurchaseDetail_U")
                .Parameter(p => p.OddID, "OddID")
                .Parameter(p => p.ReqID, "ReqID")
                .Parameter(p => p.OrdID, "OrdID")
                .Parameter(p => p.BslID, "BslID")
                .Parameter(p => p.CceID, "CceID")
                .Parameter(p => p.ArtCode, "ArtCode")
                .Parameter(p => p.OddQuantity, "OddQuantity")
                .Parameter(p => p.OddUnitPrice, "OddUnitPrice")
                .Parameter(p => p.OddAmount, "OddAmount")
                .Parameter(p => p.UnitMeasurement, "UnitMeasurement")
                .Parameter(p => p.OddDiscountPercentage, "OddDiscountPercentage")
                .Parameter(p => p.OddDiscount, "OddDiscount")
                .Parameter(p => p.TaxCode, "TaxCode")
                .Parameter(p => p.DerNumLine, "DerNumLine")
                .Parameter(p => p.OddDescription, "OddDescription")
                .Parameter(p => p.OddTaxAmount, "OddTaxAmount")
                .Parameter(p => p.OddTaxPercentage, "OddTaxPercentage")
                .Parameter(p => p.OrdExchangeRateCurrency, "OrdExchangeRateCurrency")
                .Parameter(p => p.TypeCost, "TypeCost")
                .Parameter(p => p.OddDate, "OddDate")
                .Parameter(p => p.SitCode, "SitCode")
                .Parameter(p => p.TypeCurrency, "TypeCurrency")
                .Parameter(p => p.WhsCode, "WhsCode")
                .Parameter(p => p.ComID, "ComID")
                .Parameter(p => p.SisCode, "SisCode")
                .Parameter(p => p.PrjCode, "PrjCode")
                .Parameter(p => p.OddObservation, "OddObservation")
                .Parameter(p => p.OddAccount, "OddAccount")
                .Parameter(p => p.OddStatus, "OddStatus")
                .Parameter(p => p.OddRate, "OddRate")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.DerID, "DerID")
              ));
        }
    }
}
