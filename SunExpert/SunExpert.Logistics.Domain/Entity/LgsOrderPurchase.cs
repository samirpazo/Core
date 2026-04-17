using System;
using System.Collections.Generic;

namespace SunExpert.Logistics.Domain
{
    public class LgsOrderPurchase
    {
        public int OrdID { get; set; }
        public Byte? TypeObject { get; set; }
        public int? ClassOperationPurchase { get; set; }
        public int? ConID { get; set; }
        public string SupCode { get; set; }
        public string SupName { get; set; }
        public int? AreID { get; set; }
        public string QuoteNumber { get; set; }
        public int? CmpID { get; set; }
        public int? TypePurchase { get; set; }
        public string OrdObservation { get; set; }
        public int? AreIDRequest { get; set; }
        public byte? TypeCurrency { get; set; }
        public int? ManagerPurchase { get; set; }
        public byte? OfficePurchase { get; set; }
        public decimal? OrdTaxAmount { get; set; }
        public decimal? OrdSubTotal { get; set; }
        public decimal? OrdTotal { get; set; }
        public decimal? OrdDiscuont { get; set; }
        public decimal? OrdDiscountPercentage { get; set; }
        public decimal? OrdExchangeRateCurrency { get; set; }
        public byte? TypeOrder { get; set; }
        public DateTime? OrdDate { get; set; }
        public string DocNumInput { get; set; }
        public string DocNumOutput { get; set; }
        public DateTime? DateInput { get; set; }
        public byte OrdStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string DateOutput { get; set; }
        public int? OrdSeries { get; set; }
        public int? OrdDocNum { get; set; }
        public int? PytID { get; set; }
        public string OrdCardCode { get; set; }
        public string OrdCardName { get; set; }
        public string OrdDocCur { get; set; }
        public decimal? OrdDocRate { get; set; }
        public string OrdConti { get; set; }
        public string OrdOp { get; set; }
        public string OrdCompra { get; set; }
        public string OrdAttach1 { get; set; }
        public string OrdAttach2 { get; set; }
        public string OrdAttach3 { get; set; }
        public string OrdAttach4 { get; set; }

        public int? OrdGoodService { get; set; }


        //public string OrdAdditionalExpense { get; set; }
        //public string OrdReasonTransfer { get; set; }
        //public string OrdSerieDocumentAttach { get; set; }
        //public string OrdNumberDocumentAttach { get; set; }
        //public string OrdTypeDocumentAttach { get; set; }


        public string OrdDocumentNumber { get; set; }




        public virtual List<LgsOrderPurchaseDetail> Detail { get; set; }
    }
}
