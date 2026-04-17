using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasAdvanceProducerCE
    {
        public int AdpID { get; set; }
        public int? PrdID { get; set; }
        public string PrdCardCode { get; set; }
        public string PrdCardName { get; set; }
        public int? FltID { get; set; }
        public string FltName { get; set; } //NameLote
        public int? FagID { get; set; }
        public string FagName { get; set; } //NameFundo
        public string FagCode { get; set; }
        public int CmaID { get; set; }
        public string CmaName { get; set; }
        public string AdpDocumentNumber { get; set; }
        public string AdpJustification { get; set; }
        public DateTime ApplicationDate { get; set; }
        public int? TypeAdvance { get; set; }
        public string TypeAdvanceText { get; set; }
        public byte? AdpStatus { get; set; }
        public string DedDescription { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? AccID { get; set; }
        public int? AreID { get; set; }
        public string AreName { get; set; }
        public string UsrName { get; set; }
        public int? UsrIDTrigger { get; set; }
        public int? AtsID { get; set; }
        public int? PrdCardCodeRc { get; set; }
        public string PrdCardCodeRcFullName { get; set; }
        public virtual List<TasAdvanceProducerDetailCE> AdvanceProducerDetail { get; set; }
        public virtual SecApprovalTransactionCE Transaction { get; set; }
        public string Observation { get; set; }
        public byte? TypeCurrency { get; set; }
        public string TypeCurrencyName { get; set; }
        public string DocNumSAP { get; set; }
        public DateTime? DocDateSAP { get; set; }
    }
}
