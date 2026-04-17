using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain;

namespace SunExpert.Logistics.Repository
{
    public class LgsOrderPurchaseConfiguration : EntityTypeConfiguration<LgsOrderPurchase>
    {
        public LgsOrderPurchaseConfiguration() : this("dbo") { }
        public LgsOrderPurchaseConfiguration(string schema)
        {
            ToTable("LgsOrderPurchase", schema);
            HasKey(x => x.OrdID);
            Property(x => x.OrdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.OrdDocumentNumber).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            //Ignore(x => x.CalculateTransport);
            //Ignore(x => x.PymID);
            //PRECISION
            Property(x => x.OrdSubTotal).HasPrecision(19, 6);
            Property(x => x.OrdTotal).HasPrecision(19, 6);
            Property(x => x.OrdTaxAmount).HasPrecision(19, 6);
            Property(x => x.OrdDiscuont).HasPrecision(19, 6);
            Property(x => x.OrdDiscountPercentage).HasPrecision(19, 6);
            Property(x => x.OrdExchangeRateCurrency).HasPrecision(19, 6);
            Property(x => x.OrdDocRate).HasPrecision(19, 6);

            MapToStoredProcedures(x =>
            x.Insert(i =>

                i.HasName("dbo.LgsOrderPurchase_I")
              .Parameter(p => p.TypeObject, "TypeObject")
              .Parameter(p => p.ClassOperationPurchase, "ClassOperationPurchase")
              .Parameter(p => p.ConID, "ConID")
              .Parameter(p => p.SupCode, "SupCode")
              .Parameter(p => p.AreID, "AreID")
              .Parameter(p => p.QuoteNumber, "QuoteNumber")
              .Parameter(p => p.CmpID, "CmpID")
              .Parameter(p => p.TypePurchase, "TypePurchase")
              .Parameter(p => p.OrdObservation, "OrdObservation")
              .Parameter(p => p.AreIDRequest, "AreIDRequest")
              .Parameter(p => p.TypeCurrency, "TypeCurrency")
              .Parameter(p => p.ManagerPurchase, "ManagerPurchase")
              .Parameter(p => p.OfficePurchase, "OfficePurchase")
              .Parameter(p => p.OrdTaxAmount, "OrdTaxAmount")
              .Parameter(p => p.OrdSubTotal, "OrdSubTotal")
              .Parameter(p => p.OrdTotal, "OrdTotal")
              .Parameter(p => p.OrdDiscuont, "OrdDiscuont")
              .Parameter(p => p.OrdDiscountPercentage, "OrdDiscountPercentage")
              .Parameter(p => p.OrdExchangeRateCurrency, "OrdExchangeRateCurrency")
              .Parameter(p => p.TypeOrder, "TypeOrder")
              .Parameter(p => p.PytID, "PytID")
              .Parameter(p => p.OrdDate, "OrdDate")
              .Parameter(p => p.DocNumInput, "DocNumInput")
              .Parameter(p => p.DocNumOutput, "DocNumOutput")
              .Parameter(p => p.DateInput, "DateInput")
              .Parameter(p => p.OrdStatus, "OrdStatus")
              .Parameter(p => p.SecStatus, "SecStatus")
              .Parameter(p => p.DateOutput, "DateOutput")
              .Parameter(p => p.OrdSeries, "OrdSeries")
              .Parameter(p => p.OrdDocNum, "OrdDocNum")
              .Parameter(p => p.OrdCardCode, "OrdCardCode")
              .Parameter(p => p.OrdCardName, "OrdCardName")
              .Parameter(p => p.OrdDocCur, "OrdDocCur")
              .Parameter(p => p.OrdDocRate, "OrdDocRate")
              .Parameter(p => p.OrdConti, "OrdConti")
              .Parameter(p => p.OrdOp, "OrdOp")
              .Parameter(p => p.OrdCompra, "OrdCompra")
              .Parameter(p => p.OrdAttach1, "OrdAttach1")
              .Parameter(p => p.OrdAttach2, "OrdAttach2")
              .Parameter(p => p.OrdAttach3, "OrdAttach3")
              .Parameter(p => p.OrdAttach4, "OrdAttach4")
              .Parameter(p => p.SecStatus, "SecStatus")
              .Parameter(p => p.UsrCreateID, "UsrCreateID")
              .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
              .Parameter(p => p.OrdGoodService, "OrdGoodService")
              .Parameter(p => p.SupName, "SupName")

                )
            .Update(u =>
                u.HasName("dbo.LgsOrderPurchase_U")
                .Parameter(p => p.OrdID, "OrdID")
                 .Parameter(p => p.OrdDocumentNumber, "OrdDocumentNumber")
               .Parameter(p => p.TypeObject, "TypeObject")
              .Parameter(p => p.ClassOperationPurchase, "ClassOperationPurchase")
              .Parameter(p => p.ConID, "ConID")
              .Parameter(p => p.SupCode, "SupCode")
              .Parameter(p => p.AreID, "AreID")
              .Parameter(p => p.QuoteNumber, "QuoteNumber")
              .Parameter(p => p.CmpID, "CmpID")
              .Parameter(p => p.TypePurchase, "TypePurchase")
              .Parameter(p => p.OrdObservation, "OrdObservation")
              .Parameter(p => p.AreIDRequest, "AreIDRequest")
              .Parameter(p => p.TypeCurrency, "TypeCurrency")
              .Parameter(p => p.ManagerPurchase, "ManagerPurchase")
              .Parameter(p => p.OfficePurchase, "OfficePurchase")
              .Parameter(p => p.OrdTaxAmount, "OrdTaxAmount")
              .Parameter(p => p.OrdSubTotal, "OrdSubTotal")
              .Parameter(p => p.OrdTotal, "OrdTotal")
              .Parameter(p => p.OrdDiscuont, "OrdDiscuont")
              .Parameter(p => p.OrdDiscountPercentage, "OrdDiscountPercentage")
              .Parameter(p => p.OrdExchangeRateCurrency, "OrdExchangeRateCurrency")
              .Parameter(p => p.TypeOrder, "TypeOrder")
              .Parameter(p => p.PytID, "PytID")
              .Parameter(p => p.OrdDate, "OrdDate")
              .Parameter(p => p.DocNumInput, "DocNumInput")
              .Parameter(p => p.DocNumOutput, "DocNumOutput")
              .Parameter(p => p.DateInput, "DateInput")
              .Parameter(p => p.OrdStatus, "OrdStatus")
              .Parameter(p => p.SecStatus, "SecStatus")
              .Parameter(p => p.DateOutput, "DateOutput")
              .Parameter(p => p.OrdSeries, "OrdSeries")
              .Parameter(p => p.OrdDocNum, "OrdDocNum")
              .Parameter(p => p.OrdCardCode, "OrdCardCode")
              .Parameter(p => p.OrdCardName, "OrdCardName")
              .Parameter(p => p.OrdDocCur, "OrdDocCur")
              .Parameter(p => p.OrdDocRate, "OrdDocRate")
              .Parameter(p => p.OrdConti, "OrdConti")
              .Parameter(p => p.OrdOp, "OrdOp")
              .Parameter(p => p.OrdCompra, "OrdCompra")
              .Parameter(p => p.OrdAttach1, "OrdAttach1")
              .Parameter(p => p.OrdAttach2, "OrdAttach2")
              .Parameter(p => p.OrdAttach3, "OrdAttach3")
              .Parameter(p => p.OrdAttach4, "OrdAttach4")
              .Parameter(p => p.SecStatus, "SecStatus")
              .Parameter(p => p.UsrCreateID, "UsrCreateID")
              .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
              .Parameter(p => p.OrdGoodService, "OrdGoodService")
              .Parameter(p => p.SupName, "SupName")
                ));
        }

    }
}
