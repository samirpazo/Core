using System;
using System.Collections.Generic;
using SunExpert.Security.Domain;

namespace SunExpert.Logistics.Domain
{
    public class LgsOrderPurchaseCE
    {
        public int OrdID { get; set; }
        public Byte? TypeObject { get; set; }
        public int? ClassOperationPurchase { get; set; }
        public string ClassOperationPurchaseName { get; set; }
        public string TypeCurrencyName { get; set; }
        public string TypeCurrencyHelper2 { get; set; }
        public int? ConID { get; set; }
        public string SupCode { get; set; }
        public string SupName { get; set; }
        public string RucCompany { get; set; }
        public string DirectionCompany { get; set; }
        public int? DocNumSap { get; set; }
        public int? IsLogistic { get; set; }
        public string NumReq { get; set; }
        public string DocType { get; set; }
        public DateTime? DocDate { get; set; }
        public DateTime? ReqAuthorizationDate { get; set; }
        public string U_SYP_NCOTI { get; set; }
        public string PymntGroup { get; set; }
        public string DflAccount { get; set; }
        public string BankName { get; set; }
        public int? AreID { get; set; }
        public string QuoteNumber { get; set; }
        public int? PytID { get; set; }
        public int? CmpID { get; set; }
        public string CmpName { get; set; }
        public int? TypePurchase { get; set; }
        public string TypePurchaseName { get; set; }
        public string OrdObservation { get; set; }
        public int? AreIDRequest { get; set; }
        public byte? TypeCurrency { get; set; }
        public int? ManagerPurchase { get; set; }
        public byte? OfficePurchase { get; set; }
        public decimal? OrdTaxAmount { get; set; }
        public decimal? OrdSubTotal { get; set; }
        public decimal? OrdTotal { get; set; } //LO PASE A DECIMAL POR EL MOMENTO
        public decimal? OrdDiscuont { get; set; }
        public decimal? OrdDiscountPercentage { get; set; }
        public decimal? OrdExchangeRateCurrency { get; set; }
        public byte? TypeOrder { get; set; }
        public DateTime? OrdDate { get; set; }
        public string DocNumInput { get; set; }
        public string DocNumOutput { get; set; }
        public DateTime? DateInput { get; set; }
        public byte? OrdStatus { get; set; }
        public string OrdStatusName { get; set; }
        public string DateOutput { get; set; }
        public int? OrdSeries { get; set; }
        public int? OrdDocNum { get; set; }
        public string OrdCardCode { get; set; }
        public string OrdCardName { get; set; }
        public string OrdDocumentNumber { get; set; }
        public string OrdDocCur { get; set; }

        public decimal? OrdDocRate { get; set; }
        public string OrdConti { get; set; }
        public string OrdOp { get; set; }
        public string OrdCompra { get; set; }
        public string OrdAttach1 { get; set; }
        public string OrdAttach2 { get; set; }
        public string OrdAttach3 { get; set; }
        public string OrdAttach4 { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? OrdContactPerson { get; set; }
        public int? OrdSalesPerson { get; set; }
        public decimal? OddTaxAmount { get; set; }

        public int? OrdGoodService { get; set; }

        public virtual List<LgsOrderPurchaseDetailCE> Detail { get; set; }
        public SecApprovalTransactionCE Transaction { get; set; }

        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? UsrID { get; set; }


        public string NtpFullName { get; set; }
        public string AreName { get; set; }
        public string UsrName { get; set; }
        public string OrdInvoice { get; set; }
        public DateTime? OrdDateInvoice { get; set; }
        public int? DocEntry { get; set; }

        //APPROVAL TRANSACTION
        public int? AtsID { get; set; }
        public byte? AtsStatus { get; set; }
        public int? AccID { get; set; }
        public int? UsrIDTrigger { get; set; }
        public int? PstID { get; set; }
        public string AtsObservation { get; set; }
        public string OrdDateS { get; set; }
        public int? IsEditOrder { get; set; }
        public string AreNamesReq { get; set; }

    }
}
